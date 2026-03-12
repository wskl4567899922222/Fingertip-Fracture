using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(LayoutElement))]
public class PageSizeToViewport : MonoBehaviour
{
    public RectTransform viewport; // ScrollRect 的 Viewport
    private LayoutElement _le;

    private void Awake()
    {
        _le = GetComponent<LayoutElement>();
    }

    private void OnEnable()
    {
        Apply();
    }

    public void Apply()
    {
        if (viewport == null) return;
        _le.preferredWidth = viewport.rect.width;
        _le.preferredHeight = viewport.rect.height; // 高度不想锁死可删掉这行
    }
}
