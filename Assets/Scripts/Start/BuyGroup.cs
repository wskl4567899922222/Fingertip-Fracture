using UnityEngine;
using UnityEngine.UI;

public class BuyGroup : MonoBehaviour
{
    public Image[] Grades;

    [Header("颜色配置")]
    public Color32 normalColor = new Color32(255, 255, 255, 255);
    public Color32 boughtColor = new Color32(0, 122, 255, 255);

    private int _boughtCount;

    private void Awake()
    {
        Refresh();
    }

    /// <summary>
    /// 点亮下一档（从索引0开始依次点亮）
    /// 返回：是否成功点亮
    /// </summary>
    public bool BuyNext()
    {
        if (Grades == null || Grades.Length == 0) return false;
        if (_boughtCount >= Grades.Length) return false;

        Image img = Grades[_boughtCount];
        if (img != null)
        {
            img.color = boughtColor;
        }

        _boughtCount++;
        return true;
    }

    public bool IsMax()
    {
        return Grades != null && _boughtCount >= Grades.Length;
    }

    public int GetBoughtCount()
    {
        return _boughtCount;
    }

    /// <summary>
    /// 重刷：前 boughtCount 个蓝色，其余白色
    /// </summary>
    public void Refresh()
    {
        if (Grades == null) return;

        for (int i = 0; i < Grades.Length; i++)
        {
            if (Grades[i] == null) continue;
            Grades[i].color = (i < _boughtCount) ? boughtColor : normalColor;
        }
    }

    /// <summary>
    /// 外部直接设置进度
    /// </summary>
    public void SetBoughtCount(int count)
    {
        if (Grades == null)
        {
            _boughtCount = 0;
            return;
        }

        _boughtCount = Mathf.Clamp(count, 0, Grades.Length);
        Refresh();
    }

    /// <summary>
    /// 清空购买进度（可选）
    /// </summary>
    public void ResetBoughtCount()
    {
        _boughtCount = 0;
        Refresh();
    }
}