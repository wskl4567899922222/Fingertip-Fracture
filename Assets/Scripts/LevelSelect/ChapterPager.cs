using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ChapterPager : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    public ScrollRect scrollRect;
    public RectTransform content;
    public RectTransform viewport;

    [Header("Snapping")]
    public float snapSpeed = 12f;
    public float dragPageThresholdPixels = 80f;

    public int CurrentPage { get; private set; } = 0;

    public System.Action<int> onPageChanged;

    private bool _dragging = false;
    private float _targetX = 0f;
    private float _beginDragX = 0f;

    private int PageCount => content != null ? content.childCount : 0;

    private void Reset()
    {
        scrollRect = GetComponent<ScrollRect>();
    }

    private void Awake()
    {
        if (scrollRect == null) scrollRect = GetComponent<ScrollRect>();

        if (scrollRect != null)
        {
            if (content == null) content = scrollRect.content;
            if (viewport == null) viewport = scrollRect.viewport;

            scrollRect.horizontal = true;
            scrollRect.vertical = false;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;
            scrollRect.inertia = false;
        }
    }

    private void Start()
    {
        if (viewport == null && scrollRect != null)
        {
            viewport = scrollRect.viewport;
        }

        if (PageCount > 0)
        {
            SetPage(CurrentPage, false);
        }
    }

    private void Update()
    {
        if (_dragging) return;
        if (PageCount <= 1) return;
        if (content == null || viewport == null) return;

        Vector2 pos = content.anchoredPosition;
        float newX = Mathf.Lerp(pos.x, _targetX, Time.unscaledDeltaTime * snapSpeed);

        // 再保险：强制夹紧，避免最后一页还能拖出空白
        newX = Mathf.Clamp(newX, GetMinX(), 0f);

        content.anchoredPosition = new Vector2(newX, pos.y);

        if (Mathf.Abs(newX - _targetX) < 0.5f)
        {
            content.anchoredPosition = new Vector2(_targetX, pos.y);
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (PageCount <= 1 || content == null) return;

        _dragging = true;
        _beginDragX = content.anchoredPosition.x;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (PageCount <= 1 || content == null || viewport == null)
        {
            _dragging = false;
            return;
        }

        _dragging = false;

        float endX = content.anchoredPosition.x;
        float delta = endX - _beginDragX;

        int targetPage = CurrentPage;

        // 向左拖（内容往左，x 更小） -> 下一页
        if (delta < -dragPageThresholdPixels)
        {
            targetPage = CurrentPage + 1;
        }
        // 向右拖 -> 上一页
        else if (delta > dragPageThresholdPixels)
        {
            targetPage = CurrentPage - 1;
        }
        else
        {
            targetPage = GetNearestPage();
        }

        SetPage(targetPage, true);
    }

    public void SetPage(int pageIndex, bool animate)
    {
        if (PageCount <= 0 || content == null || viewport == null) return;

        pageIndex = Mathf.Clamp(pageIndex, 0, PageCount - 1);
        CurrentPage = pageIndex;

        float pageWidth = viewport.rect.width;
        float targetX = -pageIndex * pageWidth;

        // 最后一页物理锁死
        targetX = Mathf.Clamp(targetX, GetMinX(), 0f);

        _targetX = targetX;

        if (!animate)
        {
            Vector2 pos = content.anchoredPosition;
            content.anchoredPosition = new Vector2(_targetX, pos.y);
        }

        onPageChanged?.Invoke(CurrentPage);
    }

    private int GetNearestPage()
    {
        if (PageCount <= 1 || content == null || viewport == null) return 0;

        float pageWidth = viewport.rect.width;
        float raw = -content.anchoredPosition.x / pageWidth;
        int nearest = Mathf.RoundToInt(raw);

        return Mathf.Clamp(nearest, 0, PageCount - 1);
    }

    private float GetMinX()
    {
        if (content == null || viewport == null) return 0f;

        float contentWidth = content.rect.width;
        float viewportWidth = viewport.rect.width;

        if (contentWidth <= viewportWidth) return 0f;

        return -(contentWidth - viewportWidth);
    }
}