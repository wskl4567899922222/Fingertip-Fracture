//using System.Collections;
//using UnityEngine;
//using UnityEngine.UI;

///// <summary>
///// 无限循环歌曲列表（竖直方向）
///// 关键修复：
///// 1) 初始化延迟一帧，避免 itemsRoot 还没生成完导致 childCount 偶尔很小
///// 2) 运行中监测 itemsRoot.childCount 变化，自动 Rebuild，避免“时有时无”
///// 3) 模板不强依赖第0个：可手动拖 template
///// </summary>
//[RequireComponent(typeof(ScrollRect))]
//public class InfiniteParallelogramSongScroll : MonoBehaviour
//{
//    [Header("ScrollRect 相关")]
//    public ScrollRect scrollRect;
//    public RectTransform viewport;
//    public RectTransform contentDriver;    // 仅用于被 ScrollRect 拖动的“驱动 content”
//    public RectTransform itemsRoot;        // 真实 item 的父节点（每个子节点一个 item）

//    [Header("（可选）模板节点")]
//    [Tooltip("建议手动拖拽模板节点。若不设置，则默认用 itemsRoot 的第 0 个子节点作为模板。")]
//    public RectTransform template;

//    [Header("条目尺寸（必须和 ItemRoot 的 RectTransform 匹配）")]
//    public float itemHeight = 100f;
//    public float itemSpacing = 20f;

//    [Header("平行四边形参数")]
//    public float baseX = 108f;
//    public float slope = 0.3f;

//    [Header("布局参数")]
//    public float startY = 120f;
//    [Range(0f, 1f)]
//    public float scrollOffset = 0.5f;

//    // ===== 内部状态 =====
//    float _step;
//    RectTransform[] _cells;
//    int _itemCount;
//    bool _initialized;

//    // 用于自动检测 itemsRoot 子节点变化
//    int _lastChildCount = -1;

//    void Reset()
//    {
//        scrollRect = GetComponent<ScrollRect>();
//    }

//    void Awake()
//    {
//        if (!scrollRect) scrollRect = GetComponent<ScrollRect>();
//        if (!viewport && scrollRect) viewport = scrollRect.viewport;
//    }

//    void OnEnable()
//    {
//        // 关键：延迟初始化，等外部把 itemsRoot 子节点生成完
//        StartCoroutine(CoInitWhenReady());
//    }

//    IEnumerator CoInitWhenReady()
//    {
//        _initialized = false;

//        if (!ValidateRefs())
//        {
//            enabled = false;
//            yield break;
//        }

//        InitScrollRect();

//        // 等到“至少 模板 + 1 个数据节点”再初始化
//        // 避免你截图里那种：偶尔只剩一条
//        while (true)
//        {
//            yield return new WaitForEndOfFrame();

//            int childCount = itemsRoot.childCount;
//            if (childCount >= 2) break;
//        }

//        // 再等一帧，防止同一帧还在增删节点
//        yield return new WaitForEndOfFrame();

//        RebuildInternal();
//    }

//    bool ValidateRefs()
//    {
//        if (!scrollRect)
//        {

//            return false;
//        }

//        if (!viewport)
//        {

//            return false;
//        }

//        if (!contentDriver)
//        {

//            return false;
//        }

//        if (!itemsRoot)
//        {

//            return false;
//        }

//        return true;
//    }

//    void InitScrollRect()
//    {
//        scrollRect.content = contentDriver;
//        scrollRect.horizontal = false;
//        scrollRect.vertical = true;
//        scrollRect.movementType = ScrollRect.MovementType.Unrestricted;
//        scrollRect.inertia = true;
//        Vector2 pos = itemsRoot.anchoredPosition;
//        pos.x = -60f;
//        itemsRoot.anchoredPosition = pos;
//        if (scrollRect.verticalScrollbar)
//            scrollRect.verticalScrollbar.gameObject.SetActive(false);
//    }

//    void InitSizes()
//    {
//        _step = itemHeight + itemSpacing;

//        // contentDriver 高度必须 > 0，否则 ScrollRect 拖拽不生效
//        var size = contentDriver.sizeDelta;
//        size.y = Mathf.Max(1f, viewport.rect.height);
//        contentDriver.sizeDelta = size;


//    }

//    /// <summary>
//    /// 更稳的抓取方式：
//    /// - 优先使用手动拖拽的 template
//    /// - 否则 fallback 到第 0 个子节点
//    /// - 其余全部当作数据节点
//    /// </summary>
//    void InitCells()
//    {
//        int childCount = itemsRoot.childCount;
//        if (childCount < 2)
//        {
//            _itemCount = 0;
//            _cells = null;
//            return;
//        }

//        RectTransform tpl = template;
//        if (!tpl)
//        {
//            tpl = itemsRoot.GetChild(0) as RectTransform;
//        }

//        // 模板必须属于 itemsRoot
//        if (!tpl || tpl.parent != itemsRoot)
//        {

//            tpl = itemsRoot.GetChild(0) as RectTransform;
//        }

//        // 隐藏模板（不参与滚动显示）
//        if (tpl) tpl.gameObject.SetActive(false);

//        // 收集所有“非模板”的子节点
//        // 注意：不要假设模板一定在 index=0
//        var list = new System.Collections.Generic.List<RectTransform>(childCount - 1);
//        for (int i = 0; i < childCount; i++)
//        {
//            var rt = itemsRoot.GetChild(i) as RectTransform;
//            if (!rt) continue;
//            if (tpl && rt == tpl) continue;
//            list.Add(rt);
//        }

//        _cells = list.ToArray();
//        _itemCount = _cells.Length;

//        // 如果你希望初始化时先全部隐藏，避免旧状态残留
//        for (int i = 0; i < _cells.Length; i++)
//        {
//            if (_cells[i]) _cells[i].gameObject.SetActive(true);
//        }
//    }

//    void RebuildInternal()
//    {
//        InitCells();
//        InitSizes();

//        _lastChildCount = itemsRoot.childCount;
//        _initialized = _itemCount > 0;

//        // 初次布局
//        UpdateLayout(GetPosition());
//    }

//    void LateUpdate()
//    {
//        if (!enabled) return;
//        if (!itemsRoot) return;

//        // 运行中如果 itemsRoot 子节点变化（外部重新生成/增删/重排），自动重建
//        if (_lastChildCount != itemsRoot.childCount)
//        {
//            // 等一帧让外部把节点生成完整，避免抓到中间态
//            StartCoroutine(CoRebuildNextFrame());
//        }

//        if (!_initialized || _cells == null || _cells.Length == 0) return;

//        UpdateLayout(GetPosition());
//    }

//    IEnumerator CoRebuildNextFrame()
//    {
//        // 避免同一帧重复触发 rebuild
//        int target = itemsRoot.childCount;
//        _lastChildCount = target;

//        yield return new WaitForEndOfFrame();
//        yield return new WaitForEndOfFrame();

//        RebuildInternal();
//    }

//    float GetPosition()
//    {
//        float scrollY = contentDriver.anchoredPosition.y;
//        return scrollY / _step;
//    }

//    void UpdateLayout(float position)
//    {
//        if (_itemCount == 0) return;

//        float p = position - scrollOffset;

//        // 用 Floor 更稳定，避免 Ceil 在边界处来回抖动导致“偶发跳动/错位”
//        int firstIndex = Mathf.FloorToInt(p);
//        float firstPos = p - firstIndex; // [0,1)

//        // 让 firstPos 表示 “距离顶部的偏移”
//        // 我们希望第一个显示的 cell 逻辑位置从 0 开始
//        float baseLogicalPos = -firstPos;

//        // 这里我们仍然遍历全部 cells（你目前的结构是一条数据一个节点）
//        // 如果你未来想做“少量可复用池”，可以把循环改成 visibleCount
//        for (int i = 0; i < _cells.Length; i++)
//        {
//            int dataIndex = CircularIndex(firstIndex + i, _itemCount);
//            float logicalPos = baseLogicalPos + i;

//            RectTransform cell = _cells[dataIndex];
//            if (!cell) continue;

//            float y = -logicalPos * _step + startY;
//            float x = baseX + y * slope;

//            cell.anchoredPosition = new Vector2(x, y);
//            if (!cell.gameObject.activeSelf) cell.gameObject.SetActive(true);
//        }
//    }

//    public void ScrollToIndex(int index)
//    {
//        if (!_initialized || _itemCount == 0) return;

//        index = Mathf.Clamp(index, 0, _itemCount - 1);

//        float position = index;
//        float scrollY = position * _step;

//        var ap = contentDriver.anchoredPosition;
//        ap.y = scrollY;
//        contentDriver.anchoredPosition = ap;

//        UpdateLayout(position);
//    }

//    public void RebuildCellsFromItemsRoot()
//    {
//        if (!ValidateRefs()) return;
//        StartCoroutine(CoRebuildNextFrame());
//    }

//    int CircularIndex(int i, int size)
//    {
//        if (size < 1) return 0;
//        int m = i % size;
//        return m < 0 ? m + size : m;
//    }
//}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 非无限循环歌曲列表（竖直方向）
/// ✅ ScrollRect 负责滚动 Y
/// ✅ 我们只根据“可视 y”实时计算 x（平行四边形）
/// </summary>
[RequireComponent(typeof(ScrollRect))]
public class InfiniteParallelogramSongScroll : MonoBehaviour
{
    [Header("ScrollRect 相关")]
    public ScrollRect scrollRect;
    public RectTransform viewport;
    public RectTransform contentDriver;    // ScrollRect.content（会被 ScrollRect 移动）
    public RectTransform itemsRoot;        // item 的父节点（每个子节点一个 item，通常是 contentDriver 的子物体）

    [Header("（可选）模板节点")]
    [Tooltip("建议手动拖拽模板节点。若不设置，则默认用 itemsRoot 的第 0 个子节点作为模板。")]
    public RectTransform template;

    [Header("条目尺寸（必须和 ItemRoot 的 RectTransform 匹配）")]
    public float itemHeight = 100f;
    public float itemSpacing = 20f;

    [Header("平行四边形参数")]
    public float baseX = 108f;
    public float slope = 0.3f;

    [Header("布局参数")]
    public float startY = 120f;

    [Header("上下留白（建议给一点，不然最后一项贴底不好看）")]
    public float topPadding = 0f;
    public float bottomPadding = 200f;

    float _step;
    RectTransform[] _cells;
    float[] _baseY;              // 每个 cell 在 content 内的固定 y（不随滚动改变）
    int _itemCount;
    bool _initialized;
    int _lastChildCount = -1;

    void Reset()
    {
        scrollRect = GetComponent<ScrollRect>();
    }

    void Awake()
    {
        if (!scrollRect) scrollRect = GetComponent<ScrollRect>();
        if (!viewport && scrollRect) viewport = scrollRect.viewport;
    }

    void OnEnable()
    {
        StartCoroutine(CoInitWhenReady());
    }

    IEnumerator CoInitWhenReady()
    {
        _initialized = false;

        if (!ValidateRefs())
        {
            enabled = false;
            yield break;
        }

        InitScrollRect();

        // 等 itemsRoot 至少有 1 个数据节点
        while (true)
        {
            yield return new WaitForEndOfFrame();
            if (itemsRoot.childCount >= 1) break;
        }

        yield return new WaitForEndOfFrame();
        RebuildInternal();
    }

    bool ValidateRefs()
    {
        if (!scrollRect) return false;
        if (!viewport) return false;
        if (!contentDriver) return false;
        if (!itemsRoot) return false;
        return true;
    }

    void InitScrollRect()
    {
        scrollRect.content = contentDriver;
        scrollRect.horizontal = false;
        scrollRect.vertical = true;

        // ✅ 非无限：必须 Clamped
        scrollRect.movementType = ScrollRect.MovementType.Clamped;

        scrollRect.inertia = true;

        // 你之前的偏移保留
        var pos = itemsRoot.anchoredPosition;
        pos.x = -60f;
        pos.y = 9f;
        itemsRoot.anchoredPosition = pos;

        if (scrollRect.verticalScrollbar)
            scrollRect.verticalScrollbar.gameObject.SetActive(false);
    }

    void InitCells()
    {
        int childCount = itemsRoot.childCount;
        if (childCount <= 0)
        {
            _cells = null;
            _baseY = null;
            _itemCount = 0;
            return;
        }

        RectTransform tpl = template;
        if (!tpl && childCount > 0)
            tpl = itemsRoot.GetChild(0) as RectTransform;

        // 模板必须属于 itemsRoot，否则忽略
        if (tpl && tpl.parent != itemsRoot) tpl = null;

        // 隐藏模板
        if (tpl) tpl.gameObject.SetActive(false);

        var list = new List<RectTransform>(childCount);
        for (int i = 0; i < childCount; i++)
        {
            var rt = itemsRoot.GetChild(i) as RectTransform;
            if (!rt) continue;
            if (tpl && rt == tpl) continue;
            list.Add(rt);
        }

        _cells = list.ToArray();
        _itemCount = _cells.Length;

        _baseY = new float[_itemCount];

        for (int i = 0; i < _cells.Length; i++)
        {
            if (_cells[i]) _cells[i].gameObject.SetActive(true);
        }
    }

    void InitSizesAndBasePos()
    {
        _step = itemHeight + itemSpacing;

        // ✅ 1) 固定每个 cell 在 content 内的 y（不随滚动改变）
        for (int i = 0; i < _itemCount; i++)
        {
            float y = -(i * _step) + startY - topPadding;
            _baseY[i] = y;

            if (_cells[i])
            {
                var ap = _cells[i].anchoredPosition;
                ap.y = y;
                _cells[i].anchoredPosition = ap;
            }
        }

        // ✅ 2) content 高度要足够大，ScrollRect 才会允许往下拖
        // 经验公式：列表总长度 + 底部留白 + viewport 高度（保证最后一项能滚到上来）
        float listLen = (_itemCount <= 0) ? 0f : ((_itemCount - 1) * _step);
        float contentH = Mathf.Max(viewport.rect.height, startY + listLen + bottomPadding);

        var size = contentDriver.sizeDelta;
        size.y = contentH;
        contentDriver.sizeDelta = size;

        // 可选：重置到顶部
        // contentDriver.anchoredPosition = Vector2.zero;
    }

    void RebuildInternal()
    {
        InitCells();
        InitSizesAndBasePos();

        _lastChildCount = itemsRoot.childCount;
        _initialized = _itemCount > 0;

        UpdateLayoutX();
    }

    void LateUpdate()
    {
        if (!enabled) return;
        if (!itemsRoot) return;

        if (_lastChildCount != itemsRoot.childCount)
        {
            StartCoroutine(CoRebuildNextFrame());
        }

        if (!_initialized || _cells == null || _cells.Length == 0) return;

        // 只更新 X（平行四边形效果），Y 由 ScrollRect + 固定 baseY 负责
        UpdateLayoutX();
    }

    IEnumerator CoRebuildNextFrame()
    {
        _lastChildCount = itemsRoot.childCount;
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        RebuildInternal();
    }

    void UpdateLayoutX()
    {
        float scrollY = contentDriver.anchoredPosition.y;

        for (int i = 0; i < _itemCount; i++)
        {
            var cell = _cells[i];
            if (!cell) continue;

            // cell 在屏幕中的“可视 y” = baseY - scrollY
            float visibleY = _baseY[i] - scrollY;

            float x = baseX + visibleY * slope;

            var ap = cell.anchoredPosition;
            ap.x = x;          // ✅ 只改 x
            ap.y = _baseY[i];  // ✅ y 保持固定（不手动减 scrollY）
            cell.anchoredPosition = ap;
        }
    }

    /// <summary>滚到指定 uiIndex（0..itemCount-1）</summary>
    public void ScrollToIndex(int index)
    {
        if (!_initialized || _itemCount == 0) return;

        index = Mathf.Clamp(index, 0, _itemCount - 1);

        float targetScrollY = index * _step;

        var ap = contentDriver.anchoredPosition;
        ap.y = targetScrollY;
        contentDriver.anchoredPosition = ap;

        UpdateLayoutX();
    }

    public void RebuildCellsFromItemsRoot()
    {
        if (!ValidateRefs()) return;
        StartCoroutine(CoRebuildNextFrame());
    }
}