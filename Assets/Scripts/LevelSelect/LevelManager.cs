using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class LevelProgress
{
    private const string KEY = "MaxUnlockedLevel"; // 1-based

    /// <summary>
    /// 初始化：如果没有存档，则默认只解锁第1关
    /// </summary>
    public static void InitIfNeeded()
    {
        if (!PlayerPrefs.HasKey(KEY))
        {
            PlayerPrefsUtil.SetInt(KEY, 1);
            PlayerPrefs.Save();
        }
    }

    /// <summary>
    /// 获取当前最高已解锁关卡，默认解锁第1关
    /// </summary>
    public static int GetMaxUnlockedLevel()
    {
        return PlayerPrefsUtil.GetInt(KEY, 1);
    }

    /// <summary>
    /// 测试：全部解锁
    /// </summary>
    public static void UnlockAll(int totalLevelCount)
    {
        totalLevelCount = Mathf.Max(1, totalLevelCount);
        SetMaxUnlockedLevel(totalLevelCount);
    }

    /// <summary>
    /// 设置最高已解锁关卡
    /// </summary>
    public static void SetMaxUnlockedLevel(int value)
    {
        value = Mathf.Max(1, value);
        PlayerPrefsUtil.SetInt(KEY, value);
    }

    /// <summary>
    /// 通关当前关卡后解锁下一关
    /// </summary>
    public static void UnlockNext(int currentLevel)
    {
        int nextLevel = currentLevel + 1;
        int maxUnlocked = GetMaxUnlockedLevel();

        if (nextLevel > maxUnlocked)
        {
            SetMaxUnlockedLevel(nextLevel);
        }
    }
}

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Prefabs & Parents")]
    public ChapterGroup chapterGroupPrefab;
    public RectTransform chaptersRoot;   // ScrollRect 的 Content
    public RectTransform viewport;       // ScrollRect 的 Viewport
    public LevelItem levelItemPrefab;

    [Header("Right Panel")]
    public LevelInfoPanel infoPanel;

    [Header("Pager")]
    public ChapterPager pager;
    public TMP_Text ChapterNameText;

    [Header("Test")]
    public bool unlockAllOnStart = false;

    private const int LEVELS_PER_CHAPTER = 4;

    private readonly List<ChapterGroup> _chapterGroups = new();
    private readonly Dictionary<int, LevelItem> _levelItemMap = new();
    private readonly Dictionary<int, int> _chapterBossLevel = new();

    private List<int> _chaptersSorted = new();
    private List<Level> _allLevelsCache = new();

    private int _selectedLevel = 1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // 默认只解锁第1关
        LevelProgress.InitIfNeeded();
    }

    private void Start()
    {
        if (unlockAllOnStart)
        {
            UnlockAllForTest();
        }

        BuildLevelUI();

        int maxUnlocked = LevelProgress.GetMaxUnlockedLevel();
        int pageIndex = GetChapterIndexByLevel(maxUnlocked);

        Debug.Log("解锁关卡 " + maxUnlocked + " 页面 " + pageIndex);

        if (pager != null)
        {
            pager.onPageChanged = OnChapterPageChanged;
            pager.SetPage(pageIndex, false);
        }
        else
        {
            SelectLevel(Mathf.Max(1, maxUnlocked));
        }
    }

    /// <summary>
    /// 测试用：全部解锁
    /// </summary>
    public void UnlockAllForTest()
    {
        LevelHelper helper = HelperMgr.Instance().GetHelper<LevelHelper>();
        int total = helper.GetCount();
        LevelProgress.UnlockAll(total);
    }

    /// <summary>
    /// 构建关卡UI
    /// </summary>
    public void BuildLevelUI()
    {
        ClearUI();

        LevelHelper helper = HelperMgr.Instance().GetHelper<LevelHelper>();
        List<Level> levels = LoadAllLevels(helper);
        if (levels == null || levels.Count == 0)
        {
            return;
        }

        _allLevelsCache = levels.OrderBy(l => l.level).ToList();

        _chaptersSorted = _allLevelsCache
            .Select(l => l.chapter)
            .Distinct()
            .OrderBy(c => c)
            .ToList();

        _chapterBossLevel.Clear();
        foreach (IGrouping<int, Level> chapterLevels in _allLevelsCache.GroupBy(l => l.chapter))
        {
            _chapterBossLevel[chapterLevels.Key] = chapterLevels.Max(l => l.level);
        }

        int maxUnlocked = LevelProgress.GetMaxUnlockedLevel();

        foreach (int chapter in _chaptersSorted)
        {
            ChapterGroup group = Instantiate(chapterGroupPrefab, chaptersRoot);
            group.gameObject.SetActive(true);
            group.Bind(chapter);

            FitChapterGroupToViewport(group);
            _chapterGroups.Add(group);

            int firstLevel = (chapter - 1) * LEVELS_PER_CHAPTER + 1;
            int lastLevel = firstLevel + LEVELS_PER_CHAPTER - 1;

            int bossLevel = _chapterBossLevel.ContainsKey(chapter) ? _chapterBossLevel[chapter] : -1;

            for (int levelNumber = firstLevel; levelNumber <= lastLevel; levelNumber++)
            {
                Level levelData = FindLevelInCache(levelNumber);
                if (levelData == null)
                {
                    break;
                }

                bool unlocked = levelNumber <= maxUnlocked;
                bool isBoss = levelNumber == bossLevel;

                LevelItem item = Instantiate(levelItemPrefab, group.LevelsRow);
                item.gameObject.SetActive(true);

                _levelItemMap[levelNumber] = item;
                item.Bind(levelNumber, levelData.name, unlocked, isBoss, OnLevelClicked);
            }
        }

        // 关键：手动设置 Content 宽度 = 页数 × Viewport宽度
        UpdateContentWidthExactly();

        if (pager != null)
        {
            pager.onPageChanged = OnChapterPageChanged;

            int currentPage = GetChapterIndexByLevel(_selectedLevel);
            pager.SetPage(currentPage, false);
        }
        else
        {
            int maxLevel = LevelProgress.GetMaxUnlockedLevel();
            SelectLevel(maxLevel);
        }
    }

    /// <summary>
    /// 每个章节页宽高等于 Viewport，保证一页一个章节
    /// </summary>
    private void FitChapterGroupToViewport(ChapterGroup group)
    {
        if (group == null || viewport == null) return;

        RectTransform groupRect = group.GetComponent<RectTransform>();
        if (groupRect == null) return;

        // 子页本身也固定到左上系，避免布局参与时产生奇怪拉伸
        groupRect.anchorMin = new Vector2(0, 0);
        groupRect.anchorMax = new Vector2(0, 1);
        groupRect.pivot = new Vector2(0, 0.5f);

        groupRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, viewport.rect.width);
        groupRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, viewport.rect.height);

        LayoutElement le = group.GetComponent<LayoutElement>();
        if (le == null) le = group.gameObject.AddComponent<LayoutElement>();

        le.minWidth = viewport.rect.width;
        le.preferredWidth = viewport.rect.width;
        le.flexibleWidth = 0;
    }

    /// <summary>
    /// 手动设置 Content 宽度，替代 ContentSizeFitter
    /// </summary>
    private void UpdateContentWidthExactly()
    {
        if (chaptersRoot == null || viewport == null) return;

        int pageCount = _chapterGroups.Count;
        if (pageCount <= 0) return;

        float pageWidth = viewport.rect.width;
        float totalWidth = pageCount * pageWidth;

        // 关键：Content 不能是 Stretch，必须固定左上角
        chaptersRoot.anchorMin = new Vector2(0, 1);
        chaptersRoot.anchorMax = new Vector2(0, 1);
        chaptersRoot.pivot = new Vector2(0, 1);

        chaptersRoot.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, totalWidth);

        // 高度至少和 viewport 一致
        float h = Mathf.Max(chaptersRoot.rect.height, viewport.rect.height);
        chaptersRoot.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, h);

        // 从最左开始
        chaptersRoot.anchoredPosition = new Vector2(0f, chaptersRoot.anchoredPosition.y);

        LayoutRebuilder.ForceRebuildLayoutImmediate(chaptersRoot);
    }
    private void ClearUI()
    {
        foreach (ChapterGroup group in _chapterGroups)
        {
            if (group != null)
            {
                Destroy(group.gameObject);
            }
        }

        _chapterGroups.Clear();
        _levelItemMap.Clear();
        _chapterBossLevel.Clear();
    }

    private List<Level> LoadAllLevels(LevelHelper helper)
    {
        List<Level> list = new List<Level>();
        int count = helper.GetCount();

        for (int i = 0; i < count; i++)
        {
            Level lv = helper.GetLevelByIndex(i);
            if (lv != null)
            {
                list.Add(lv);
            }
        }

        return list;
    }

    private void OnLevelClicked(int levelNumber)
    {
        // 只允许点击已解锁关卡
        if (levelNumber > LevelProgress.GetMaxUnlockedLevel())
        {
            return;
        }

        SelectLevel(levelNumber);
    }

    /// <summary>
    /// 分页切换时触发：更新标题、只选中当前章节内已解锁关卡
    /// </summary>
    private void OnChapterPageChanged(int pageIndex)
    {
        if (_chaptersSorted == null || _chaptersSorted.Count == 0)
        {
            return;
        }

        pageIndex = Mathf.Clamp(pageIndex, 0, _chaptersSorted.Count - 1);

        int chapter = _chaptersSorted[pageIndex];

        if (ChapterNameText != null)
        {
            ChapterNameText.text = $"CHAPTER {chapter:00}";
        }

        int firstLevel = (chapter - 1) * LEVELS_PER_CHAPTER + 1;
        int lastLevel = firstLevel + LEVELS_PER_CHAPTER - 1;
        int maxUnlocked = LevelProgress.GetMaxUnlockedLevel();

        // 找本章内最后一个已解锁关卡
        int unlockedLevelInThisChapter = -1;
        for (int lv = firstLevel; lv <= lastLevel; lv++)
        {
            if (lv <= maxUnlocked && FindLevelInCache(lv) != null)
            {
                unlockedLevelInThisChapter = lv;
            }
        }

        // 只有当前章节里存在已解锁关卡，才切换选中
        if (unlockedLevelInThisChapter != -1)
        {
            SelectLevel(unlockedLevelInThisChapter);
        }
        else
        {
            // 当前章节没有任何已解锁关，不自动选中本章第一关
            Debug.Log($"Chapter {chapter} 尚未解锁，不自动选中本章第一关。");
        }
    }

    public void SelectLevel(int levelNumber)
    {
        Level levelData = FindLevelInCache(levelNumber);
        if (levelData == null)
        {
            return;
        }

        // 只允许选中已解锁关
        if (levelNumber > LevelProgress.GetMaxUnlockedLevel())
        {
            return;
        }

        _selectedLevel = levelNumber;

        foreach (KeyValuePair<int, LevelItem> kv in _levelItemMap)
        {
            if (kv.Value == null) continue;

            if (kv.Key == levelNumber)
            {
                kv.Value.Select();
            }
            else
            {
                kv.Value.Deselect();
            }
        }

        bool isBoss = IsBossLevel(levelData);

        if (infoPanel != null)
        {
            infoPanel.Show(levelData, isBoss);
        }

        GameText.GameIndex = levelNumber - 1;
    }

    /// <summary>
    /// 通关后调用：解锁下一关 + 刷新页面 + 自动跳转到下一关所在章节
    /// </summary>
    public void OnLevelPassed(int currentLevelNumber)
    {
        LevelProgress.UnlockNext(currentLevelNumber);

        int nextLevel = currentLevelNumber + 1;

        BuildLevelUI();

        Level nextLevelData = FindLevelInCache(nextLevel);

        if (nextLevelData != null)
        {
            int nextPage = GetChapterIndexByLevel(nextLevel);

            if (pager != null)
            {
                pager.SetPage(nextPage, true);
            }

            SelectLevel(nextLevel);
        }
        else
        {
            int currentPage = GetChapterIndexByLevel(currentLevelNumber);

            if (pager != null)
            {
                pager.SetPage(currentPage, true);
            }

            SelectLevel(currentLevelNumber);
        }
    }

    private Level FindLevelInCache(int levelNumber)
    {
        if (_allLevelsCache == null || _allLevelsCache.Count == 0)
        {
            return null;
        }

        for (int i = 0; i < _allLevelsCache.Count; i++)
        {
            if (_allLevelsCache[i].level == levelNumber)
            {
                return _allLevelsCache[i];
            }
        }

        return null;
    }

    private bool IsBossLevel(Level lv)
    {
        if (lv == null)
        {
            return false;
        }

        if (_chapterBossLevel.TryGetValue(lv.chapter, out int bossLevel))
        {
            return lv.level == bossLevel;
        }

        return false;
    }

    private int GetChapterIndexByLevel(int levelNumber)
    {
        int chapter = Mathf.Max(1, ((levelNumber - 1) / LEVELS_PER_CHAPTER) + 1);
        int index = _chaptersSorted.IndexOf(chapter);
        return Mathf.Max(0, index);
    }
}