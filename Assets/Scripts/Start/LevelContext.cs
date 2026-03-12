using TMPro;
using UnityEngine;

public class LevelContext : MonoBehaviour
{
    public TMP_Text LevelText;
    public TMP_Text RankText;

    public int LevelCount;
    public string Rank;

    private void OnEnable()
    {
        GameEvents.OnTotalBuyCountChanged += HandleTotalBuyCountChanged;
    }

    private void OnDisable()
    {
        GameEvents.OnTotalBuyCountChanged -= HandleTotalBuyCountChanged;
    }

    private void Start()
    {
        LevelCount = PlayerPrefsUtil.GetInt("TotalBuyCount");
        UpdateText();
    }

    private void HandleTotalBuyCountChanged(int newCount)
    {
        LevelCount = newCount;
        UpdateText();
    }

    public void UpdateText()
    {
        var helper = HelperMgr.Instance().GetHelper<TitleHelper>();
        var rank = helper.GetTitleByCount(LevelCount);

        Rank = rank;
        LevelText.text = "LV:" + LevelCount;
        RankText.text = "еен╩:" + Rank;
    }
}