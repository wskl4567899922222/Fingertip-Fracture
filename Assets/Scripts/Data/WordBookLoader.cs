using System.Collections.Generic;
using UnityEngine;

namespace Game.Data
{
    /// <summary>
    /// 通用词书加载器：根据词书名称/ID动态加载对应的 JSON 单词列表。
    /// 支持 CET-4、CET-6、初中词汇等所有词书，统一 JSON 结构。
    /// </summary>
    public static class WordBookLoader
    {
        // 词书名称 → JSON 资源路径的映射表
        private static readonly Dictionary<string, string> BookPathMap = new Dictionary<string, string>()
        {
            { "CET4",     "Configs/CET4" },
            { "CET-4",    "Configs/CET4" },
            { "CET6",     "Configs/CET6" },
            { "CET-6",    "Configs/CET6" },
            { "Junior",   "Configs/Junior" },
            { "初中词汇",  "Configs/Junior" },
        };

        /// <summary>
        /// 根据词书ID加载对应的单词列表。
        /// 支持的 bookId: "CET4"/"CET-4", "CET6"/"CET-6", "Junior"/"初中词汇"
        /// </summary>
        public static List<string> LoadWords(string bookId)
        {
            if (string.IsNullOrEmpty(bookId))
            {
                Debug.LogWarning("[WordBookLoader] bookId 为空，使用默认 CET4");
                bookId = "CET4";
            }

            string path;
            if (!BookPathMap.TryGetValue(bookId, out path))
            {
                // 尝试直接作为路径使用
                path = "Configs/" + bookId;
                Debug.LogWarning($"[WordBookLoader] 未找到 bookId '{bookId}' 的映射, 尝试路径: {path}");
            }

            var textAsset = Resources.Load<TextAsset>(path);
            if (textAsset == null)
            {
                Debug.LogError($"[WordBookLoader] 无法加载词书文件: {path}");
                return new List<string>();
            }

            try
            {
                var root = JsonUtility.FromJson<WordBookRoot>(textAsset.text);
                if (root != null && root.root != null && root.root.words != null)
                {
                    Debug.Log($"[WordBookLoader] 成功加载词书 '{bookId}': {root.root.words.Count} 个单词 (来源: {root.root.book})");
                    return root.root.words;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[WordBookLoader] 解析词书 JSON 失败: {e.Message}");
            }

            return new List<string>();
        }

        /// <summary>
        /// 从 DefaultWord.json 加载备用词库（游戏氛围词）。
        /// </summary>
        public static List<string> LoadBackupWords()
        {
            var helper = HelperMgr.Get<DefaultWordHelper>();
            var result = new List<string>();

            if (helper != null)
            {
                // DefaultWordHelper 没有暴露列表，通过索引遍历
                for (int i = 0; i < 100; i++)
                {
                    string w = helper.GetWordByIndex(i);
                    if (string.IsNullOrEmpty(w)) break;
                    result.Add(w);
                }
            }

            if (result.Count == 0)
            {
                // 硬编码兜底：确保至少有备用词
                result.AddRange(new string[]
                {
                    "UNBELIEVABLE", "CONGRATULATIONS", "MASTERPIECE",
                    "OUTSTANDING", "BREAKTHROUGH", "INVINCIBLE-MODE", "HELLO-WORLD"
                });
            }

            Debug.Log($"[WordBookLoader] 加载备用词库: {result.Count} 个单词");
            return result;
        }

        /// <summary>
        /// 将词书显示名称转换为存储用的 bookId。
        /// </summary>
        public static string NormalizeBookId(string bookNameOrId)
        {
            if (string.IsNullOrEmpty(bookNameOrId)) return "CET-4";

            switch (bookNameOrId)
            {
                case "CET-4":
                case "CET4":
                    return "CET-4";
                case "CET-6":
                case "CET6":
                    return "CET-6";
                case "初中词汇":
                case "Junior":
                    return "Junior";
                default:
                    return bookNameOrId;
            }
        }
    }

    /// <summary>
    /// 词书 JSON 反序列化结构（CET4/CET6/Junior 共用）
    /// </summary>
    [System.Serializable]
    public class WordBookRoot
    {
        public WordBookData root;
    }

    [System.Serializable]
    public class WordBookData
    {
        public string source_file;
        public string book;
        public int count;
        public List<string> words;
    }
}
