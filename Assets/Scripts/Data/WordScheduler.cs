using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/*
  WordScheduler.cs  —— 带有记忆的智能随机播放 · 词库调度核心
  ═══════════════════════════════════════════════════════════════
  核心设计理念：等同于音乐播放器中的"智能随机播放"——
    1. 首轮随机遍历：优先曝光从未出现的新词（Elimination_Count==0），
       在同等条件下纯随机，确保新词第一时间展示给玩家。
    2. 多轮智能复习：当某长度队列所有词都已曝光，则始终抽取消灭次数最少的词，
       让薄弱单词被反复复习，形成动态平衡。
    3. 跨关卡全局互通：每个单词的 [已消灭次数] 持久化于 PlayerPrefs，
       不随关卡切换/重开而重置。

  兜底机制（异常处理）：
    A) 队列空置死锁 → 动态拼合短词（最多 MaxConcatWords 个）
    B) 长词过度复习 → 切换到游戏内置氛围备用词库，不计入进度

  公共 API：
    Initialize(bookId, words)          → 初始化词书
    SetBackupWords(words)              → 设置备用词库
    RequestWordForQueue(queueIndex)    → 按队列索引请求单词
    RequestWordForLength(minLength)    → 按最低长度请求单词
    RecordElimination(word)            → 记录消灭
    GetProgress() / GetLearnedCount()  → 进度查询
    IsFirstRoundComplete()             → 首轮背诵完成判定
    IsConcatenatedWord(word)           → 判断是否为动态拼接词
    IsBackupWord(word)                 → 判断是否为备用词库词
    GetQueueStats()                    → 获取各队列统计（调试用）
*/

namespace Game.Data
{
    [Serializable]
    public class WordEntry
    {
        public string Word;
        public int EliminationCount;

        public WordEntry(string w, int c)
        {
            Word = w;
            EliminationCount = c;
        }
    }

    /// <summary>
    /// 队列统计信息（用于调试和 UI 展示）
    /// </summary>
    public struct QueueStats
    {
        public int QueueIndex;
        public string QueueLabel;   // "A".."F"
        public int TotalWords;
        public int NewWords;        // EliminationCount == 0
        public float AverageElim;
        public int MinElim;
        public int MaxElim;
    }

    public class WordScheduler : MonoBehaviour
    {
        public static WordScheduler Instance { get; private set; }

        // ═══ 可热更新配置 ═══
        /// <summary>疲劳差值阈值：队列平均消灭次数 > 全局平均 + 此值 → 切换备用词库</summary>
        [Header("核心配置")]
        public int MaxRepeatOffset = 3;

        /// <summary>动态拼合时最多拼接的短词数量</summary>
        public int MaxConcatWords = 4;

        /// <summary>拼接词之间的分隔符</summary>
        public string ConcatSeparator = " ";

        // ═══ 备用词库 ═══
        [Header("备用词库（疲劳兜底）")]
        [SerializeField]
        private List<string> _backupWordList = new List<string>()
        {
            "UNBELIEVABLE","CONGRATULATIONS","MASTERPIECE","HELLO-WORLD",
            "AWESOME","BRILLIANT","OUTSTANDING","BREAKTHROUGH","INVINCIBLE-MODE"
        };

        // ═══ 内部数据 ═══
        private string _currentBookId;
        private List<WordEntry>[] _buckets; // 6 个队列 A..F
        private List<string> _rawWordList;  // 原始单词列表（含空格/连字符的原词）
        private HashSet<string> _rawWordSet; // 用于 O(1) 查找原始词是否存在

        // 队列标签
        private static readonly string[] QueueLabels = { "A", "B", "C", "D", "E", "F" };

        // ═══ 当前词书 ID（只读）═══
        public string CurrentBookId => _currentBookId;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this.gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }

        // ───────────────────────────────────────────
        //  初始化
        // ───────────────────────────────────────────

        /// <summary>
        /// 加载词书并按长度分为 6 个独立队列。
        /// 每个单词的 [已消灭次数] 从 PlayerPrefs 恢复（跨关卡持久化）。
        /// </summary>
        public void Initialize(string bookId, IEnumerable<string> words)
        {
            _currentBookId = bookId ?? "default";
            _rawWordList = words?.ToList() ?? new List<string>();
            _rawWordSet = new HashSet<string>(_rawWordList, StringComparer.OrdinalIgnoreCase);

            _buckets = new List<WordEntry>[6];
            for (int i = 0; i < 6; ++i) _buckets[i] = new List<WordEntry>();

            foreach (var w in _rawWordList)
            {
                if (string.IsNullOrEmpty(w)) continue;
                int len = w.Length;
                int idx = GetBucketIndexByLength(len);
                int c = LoadEliminationCount(_currentBookId, w);
                _buckets[idx].Add(new WordEntry(w, c));
            }

            Debug.Log($"[WordScheduler] 初始化完成 bookId='{_currentBookId}', 总词数={_rawWordList.Count}, " +
                      $"队列分布: A={_buckets[0].Count} B={_buckets[1].Count} C={_buckets[2].Count} " +
                      $"D={_buckets[3].Count} E={_buckets[4].Count} F={_buckets[5].Count}");
        }

        /// <summary>
        /// 设置备用词库（替换默认备用词），用于疲劳兜底。
        /// 通常从 DefaultWord.json 加载。
        /// </summary>
        public void SetBackupWords(IEnumerable<string> words)
        {
            if (words == null) return;
            _backupWordList = words.ToList();
            Debug.Log($"[WordScheduler] 备用词库已更新: {_backupWordList.Count} 个单词");
        }

        // ───────────────────────────────────────────
        //  核心发牌逻辑
        // ───────────────────────────────────────────

        /// <summary>
        /// 根据队列索引 (0-5) 请求一个单词。
        /// 遵循完整的调度优先级：新词优先 → 最少复习 → 兜底。
        /// </summary>
        public string RequestWordForQueue(int queueIndex)
        {
            int minLen = GameConsts.GetMinLengthForQueue(queueIndex);
            return RequestWordForLength(minLen);
        }

        /// <summary>
        /// 根据最低长度要求请求一个单词。核心调度入口。
        /// 调度优先级：
        ///   1. 常规发牌 → 新词(EliminationCount==0)纯随机
        ///   2. 常规发牌 → 所有词已曝光时，取 EliminationCount 最小者
        ///   3. 兜底A → 队列空 → 动态拼合短词
        ///   4. 兜底B → 队列疲劳 → 备用词库介入
        /// </summary>
        public string RequestWordForLength(int requiredMinLength)
        {
            if (_buckets == null)
            {
                Debug.LogWarning("[WordScheduler] 未初始化，返回 null");
                return null;
            }

            int targetIdx = GetBucketIndexByLength(requiredMinLength);
            var bucket = _buckets[targetIdx];

            // ═══ 兜底场景一：队列空置死锁 ═══
            if (bucket == null || bucket.Count == 0)
            {
                Debug.Log($"[WordScheduler] 队列{QueueLabels[targetIdx]}为空，触发动态拼合");
                return DynamicConcatForLength(requiredMinLength);
            }

            // ═══ 兜底场景二：长词过度复习（疲劳差值阈值触发）═══
            float globalAvg = ComputeGlobalAverageElimination();
            float bucketAvg = (float)bucket.Average(x => x.EliminationCount);

            if (bucketAvg > globalAvg + MaxRepeatOffset)
            {
                Debug.Log($"[WordScheduler] 队列{QueueLabels[targetIdx]}疲劳触发 " +
                          $"(bucketAvg={bucketAvg:F1} > globalAvg={globalAvg:F1} + {MaxRepeatOffset})，切换备用词库");
                return PickFromBackupForLength(requiredMinLength);
            }

            // ═══ 常规发牌逻辑 ═══
            // 始终取 EliminationCount 最小的候选集（含新词优先和复习逻辑）
            int minCount = bucket.Min(x => x.EliminationCount);
            var candidates = bucket.Where(x => x.EliminationCount == minCount).ToList();

            if (candidates.Count == 0)
            {
                Debug.LogWarning($"[WordScheduler] 队列{QueueLabels[targetIdx]}无候选词");
                return null;
            }

            // 在同等 EliminationCount 中纯随机
            var chosen = candidates[UnityEngine.Random.Range(0, candidates.Count)];

            if (minCount == 0)
                Debug.Log($"[WordScheduler] 发牌(新词): '{chosen.Word}' 来自队列{QueueLabels[targetIdx]}");
            else
                Debug.Log($"[WordScheduler] 发牌(复习x{minCount}): '{chosen.Word}' 来自队列{QueueLabels[targetIdx]}");

            return chosen.Word;
        }

        // ───────────────────────────────────────────
        //  消灭记录
        // ───────────────────────────────────────────

        /// <summary>
        /// 玩家成功消灭单词后调用。
        /// 智能判断：如果整个单词存在于原始词书中（即便含空格/连字符），
        /// 则作为整体记录；否则视为动态拼接词，拆分后逐一记录。
        /// </summary>
        public void RecordElimination(string word)
        {
            if (string.IsNullOrEmpty(word) || _buckets == null) return;

            // 先检查整个单词是否存在于原始词书中
            // 这样 "according to"、"ice-cream" 等原生词组不会被错误拆分
            if (_rawWordSet != null && _rawWordSet.Contains(word))
            {
                RecordSingleWord(word);
                return;
            }

            // 不在原始词书中 → 可能是动态拼接词，按分隔符拆分后逐一记录
            if (word.Contains(ConcatSeparator) || word.Contains(" ") || word.Contains("-"))
            {
                var parts = word.Split(new char[] { ' ', '-' }, StringSplitOptions.RemoveEmptyEntries);
                bool anyRecorded = false;
                foreach (var part in parts)
                {
                    if (RecordSingleWord(part))
                        anyRecorded = true;
                }
                if (!anyRecorded)
                {
                    Debug.LogWarning($"[WordScheduler] 拆分后仍未找到匹配词: '{word}'");
                }
                return;
            }

            RecordSingleWord(word);
        }

        /// <summary>
        /// 记录单个单词的消灭。返回是否成功找到并记录。
        /// </summary>
        private bool RecordSingleWord(string word)
        {
            if (string.IsNullOrEmpty(word) || _buckets == null) return false;

            var entry = _buckets.SelectMany(b => b).FirstOrDefault(e =>
                string.Equals(e.Word, word, StringComparison.OrdinalIgnoreCase));
            if (entry != null)
            {
                entry.EliminationCount += 1;
                SaveEliminationCount(_currentBookId, entry.Word, entry.EliminationCount);
                Debug.Log($"[WordScheduler] 记录消灭: '{entry.Word}' → 次数={entry.EliminationCount}");
                return true;
            }
            return false;
        }

        // ───────────────────────────────────────────
        //  进度查询 API
        // ───────────────────────────────────────────

        /// <summary>
        /// 判定是否已完成"第一轮背诵"。
        /// 条件：词书中所有单词的 EliminationCount 都 >= 1。
        /// </summary>
        public bool IsFirstRoundComplete()
        {
            if (_buckets == null) return false;
            return _buckets.SelectMany(b => b).All(e => e.EliminationCount >= 1);
        }

        /// <summary>
        /// 获取当前词书的学习进度（0~1）。
        /// 进度 = 已遍历词数 / 总词数。
        /// </summary>
        public float GetProgress()
        {
            if (_buckets == null) return 0f;
            var all = _buckets.SelectMany(b => b).ToList();
            if (all.Count == 0) return 0f;
            int learned = all.Count(e => e.EliminationCount >= 1);
            return (float)learned / all.Count;
        }

        /// <summary>
        /// 获取已遍历（消灭过至少一次）的单词数量
        /// </summary>
        public int GetLearnedCount()
        {
            if (_buckets == null) return 0;
            return _buckets.SelectMany(b => b).Count(e => e.EliminationCount >= 1);
        }

        /// <summary>
        /// 获取词书总单词数（不含备用词库）
        /// </summary>
        public int GetTotalWordCount()
        {
            if (_buckets == null) return 0;
            return _buckets.SelectMany(b => b).Count();
        }

        /// <summary>
        /// 获取当前完成的背诵轮次。
        /// 定义：所有单词中 EliminationCount 的最小值。
        /// </summary>
        public int GetCompletedRounds()
        {
            if (_buckets == null) return 0;
            var all = _buckets.SelectMany(b => b).ToList();
            if (all.Count == 0) return 0;
            return all.Min(e => e.EliminationCount);
        }

        /// <summary>
        /// 判断某单词是否属于备用词库（不计入进度结算）
        /// </summary>
        public bool IsBackupWord(string word)
        {
            if (string.IsNullOrEmpty(word)) return false;
            return _backupWordList.Any(w => string.Equals(w, word, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// 判断某单词是否为动态拼接词（不在原始词书中、且含空格/连字符）。
        /// 拼接词消灭后，参与拼接的子词分别 +1。
        /// </summary>
        public bool IsConcatenatedWord(string word)
        {
            if (string.IsNullOrEmpty(word)) return false;
            if (_rawWordSet != null && _rawWordSet.Contains(word)) return false;
            return word.Contains(" ") || word.Contains("-");
        }

        /// <summary>
        /// 获取6个队列的统计信息（用于调试或 UI 展示）
        /// </summary>
        public QueueStats[] GetQueueStats()
        {
            if (_buckets == null) return new QueueStats[0];

            var stats = new QueueStats[6];
            for (int i = 0; i < 6; i++)
            {
                var b = _buckets[i];
                stats[i] = new QueueStats
                {
                    QueueIndex = i,
                    QueueLabel = QueueLabels[i],
                    TotalWords = b.Count,
                    NewWords = b.Count(e => e.EliminationCount == 0),
                    AverageElim = b.Count > 0 ? (float)b.Average(e => e.EliminationCount) : 0f,
                    MinElim = b.Count > 0 ? b.Min(e => e.EliminationCount) : 0,
                    MaxElim = b.Count > 0 ? b.Max(e => e.EliminationCount) : 0,
                };
            }
            return stats;
        }

        /// <summary>
        /// 获取全局平均消灭次数（只读）
        /// </summary>
        public float GetGlobalAverageElimination()
        {
            return ComputeGlobalAverageElimination();
        }

        // ───────────────────────────────────────────
        //  兜底机制
        // ───────────────────────────────────────────

        /// <summary>
        /// 兜底A：动态拼合短词，达到目标长度。
        /// 策略：向下寻找平均消灭次数最低的非空队列，
        ///       从中优先取 EliminationCount 最低的词进行拼接。
        ///       防越界：最多拼 MaxConcatWords 个词。
        /// </summary>
        private string DynamicConcatForLength(int requiredMinLength)
        {
            // 从所有非空队列中找平均消灭次数最低的
            int bestIdx = -1;
            float bestAvg = float.MaxValue;
            for (int i = 0; i < _buckets.Length; ++i)
            {
                if (_buckets[i] == null || _buckets[i].Count == 0) continue;
                float avg = (float)_buckets[i].Average(x => x.EliminationCount);
                if (avg < bestAvg)
                {
                    bestAvg = avg;
                    bestIdx = i;
                }
            }

            if (bestIdx == -1)
            {
                // 所有队列均为空 → 退回备用词库
                Debug.LogWarning("[WordScheduler] 所有队列均为空，使用备用词库");
                return PickFromBackupForLength(requiredMinLength);
            }

            // 从选中队列中，按 EliminationCount 升序排列，优先取消灭次数最少的
            var sorted = _buckets[bestIdx]
                .OrderBy(x => x.EliminationCount)
                .ThenBy(x => UnityEngine.Random.value) // 同次数内随机
                .ToList();

            List<string> parts = new List<string>();
            int totalLen = 0;
            int maxWords = Math.Min(sorted.Count, MaxConcatWords);

            for (int i = 0; i < maxWords; ++i)
            {
                parts.Add(sorted[i].Word);
                totalLen += sorted[i].Word.Length;
                // 加上分隔符的长度（仅在第二个词开始算）
                if (parts.Count > 1)
                    totalLen += ConcatSeparator.Length;
                if (totalLen >= requiredMinLength) break;
            }

            string joined = string.Join(ConcatSeparator, parts);
            Debug.Log($"[WordScheduler] 动态拼合: '{joined}' (长度={joined.Length}, 目标>={requiredMinLength})");

            return joined;
        }

        /// <summary>
        /// 兜底B：从备用词库中随机选择符合长度要求的单词。
        /// 备用词不计入进度结算。
        /// </summary>
        private string PickFromBackupForLength(int requiredMinLength)
        {
            if (_backupWordList == null || _backupWordList.Count == 0)
            {
                Debug.LogWarning("[WordScheduler] 备用词库为空!");
                return "UNKNOWN";
            }

            // 优先找 >= 目标长度的
            var candidates = _backupWordList.Where(w => w.Length >= requiredMinLength).ToList();
            if (candidates.Count > 0)
            {
                string chosen = candidates[UnityEngine.Random.Range(0, candidates.Count)];
                Debug.Log($"[WordScheduler] 备用词库发牌: '{chosen}'");
                return chosen;
            }

            // 若没有足够长的，返回最长的备用词
            string longest = _backupWordList.OrderByDescending(w => w.Length).First();
            Debug.LogWarning($"[WordScheduler] 备用词库无 >={requiredMinLength} 字符的词，使用最长: '{longest}'");
            return longest;
        }

        // ───────────────────────────────────────────
        //  内部工具
        // ───────────────────────────────────────────

        /// <summary>
        /// 返回对应长度的队列索引（0..5）
        /// A(1-3) B(4-5) C(6-7) D(8-9) E(10-12) F(13+)
        /// </summary>
        private int GetBucketIndexByLength(int len)
        {
            if (len <= 3) return 0;  // A: 量大脆皮池
            if (len <= 5) return 1;  // B: 普通侦察兵池
            if (len <= 7) return 2;  // C: 标准步兵池
            if (len <= 9) return 3;  // D: 精英卫兵池
            if (len <= 12) return 4; // E: 巨型坦克池
            return 5;               // F: Boss级怪物池
        }

        /// <summary>
        /// 计算全局平均消灭次数（只计当前词书中的词，不含备用词库）
        /// </summary>
        private float ComputeGlobalAverageElimination()
        {
            var all = _buckets?.SelectMany(b => b).ToList();
            if (all == null || all.Count == 0) return 0f;
            return (float)all.Average(x => x.EliminationCount);
        }

        // ───────────────────────────────────────────
        //  持久化（PlayerPrefs）
        // ───────────────────────────────────────────

        /// <summary>
        /// 生成存储 key：WS:{bookId}:{word}
        /// 使用 URL 编码防止特殊字符问题。
        /// </summary>
        private string KeyFor(string bookId, string word)
        {
            var safe = Uri.EscapeDataString(word ?? "");
            return $"WS:{bookId}:{safe}";
        }

        private int LoadEliminationCount(string bookId, string word)
        {
            try
            {
                var key = KeyFor(bookId, word);
                return PlayerPrefs.GetInt(key, 0);
            }
            catch
            {
                return 0;
            }
        }

        private void SaveEliminationCount(string bookId, string word, int val)
        {
            try
            {
                var key = KeyFor(bookId, word);
                PlayerPrefs.SetInt(key, val);
                PlayerPrefs.Save();
            }
            catch (Exception e)
            {
                Debug.LogError("[WordScheduler] SaveEliminationCount failed: " + e.Message);
            }
        }
    }
}
