using UnityEngine;
using UnityEngine.UI;

public class UpgradePanel : MonoBehaviour
{
    public Button CloseBtn;
    public UpGradeItem[] UpGradeItems;

    private int totalCount = 0;
    private const string TotalBuyCountKey = "TotalBuyCount";

    private void Start()
    {
        if (CloseBtn != null)
        {
            CloseBtn.onClick.AddListener(Close);
        }

        InitData();

        // 订阅所有 item 的购买事件，并绑定购买前校验
        if (UpGradeItems != null)
        {
            for (int i = 0; i < UpGradeItems.Length; i++)
            {
                UpGradeItem item = UpGradeItems[i];
                if (item == null) continue;

                item.InitSaveKey(i);
                item.CanBuyHandler = TryBuyItem;

                item.OnBought -= HandleItemBought;
                item.OnBought += HandleItemBought;
            }
        }

        GameEvents.OnTotalBuyCountChanged?.Invoke(totalCount);
    }

    private void OnDestroy()
    {
        if (CloseBtn != null)
        {
            CloseBtn.onClick.RemoveListener(Close);
        }

        if (UpGradeItems != null)
        {
            for (int i = 0; i < UpGradeItems.Length; i++)
            {
                UpGradeItem item = UpGradeItems[i];
                if (item == null) continue;

                item.OnBought -= HandleItemBought;
                item.CanBuyHandler = null;
            }
        }
    }

    /// <summary>
    /// 初始化：读取每个 item 的购买次数，刷新总购买次数和 UI
    /// </summary>
    public void InitData()
    {
        EffectHelper helper = HelperMgr.Instance().GetHelper<EffectHelper>();

        totalCount = 0;

        if (UpGradeItems == null) return;

        for (int i = 0; i < UpGradeItems.Length; i++)
        {
            UpGradeItem ui = UpGradeItems[i];
            if (ui == null) continue;

            // 初始化 item 的存档 key
            ui.InitSaveKey(i);

            // 读取购买次数
            ui.LoadBuyCount();

            // 恢复进度条
            if (ui.BuyGroup != null)
            {
                ui.BuyGroup.SetBoughtCount(ui.BuyCount);
            }

            // 刷新价格
            if (ui.CoinCount != null)
            {
                int price = helper.GetValue(i, ui.BuyCount, 0);
                ui.CoinCount.text = "$" + price;
            }

            // 刷新按钮/完成状态
            ui.RefreshUI();

            totalCount += ui.BuyCount;
        }

        PlayerPrefsUtil.SetInt(TotalBuyCountKey, totalCount);
        GameEvents.OnTotalBuyCountChanged?.Invoke(totalCount);
    }

    /// <summary>
    /// 购买前判断：
    /// 1. 计算当前价格
    /// 2. coinCount < price 则 return false
    /// 3. 否则先扣钱，再允许购买
    /// </summary>
    private bool TryBuyItem(UpGradeItem item)
    {
        if (item == null) return false;

        EffectHelper helper = HelperMgr.Instance().GetHelper<EffectHelper>();
        int price = helper.GetValue(item.ItemIndex, item.BuyCount, 0);

        int coinCount = CoinManager.Instance.GetCoin();
        if (coinCount < price)
        {
            Debug.Log("金币不足，无法购买。当前金币：" + coinCount + "，需要金币：" + price);
            return false;
        }

        bool ok = CoinManager.Instance.TrySubCoin(price);
        if (!ok)
        {
            Debug.Log("扣除金币失败。");
            return false;
        }

        return true;
    }

    /// <summary>
    /// 每次购买成功后触发
    /// </summary>
    private void HandleItemBought(UpGradeItem item)
    {
        if (item == null) return;

        item.BuyCount += 1;
        item.SaveBuyCount();

        totalCount += 1;
        PlayerPrefsUtil.SetInt(TotalBuyCountKey, totalCount);

        RefreshAllPriceAndUI();

        GameEvents.OnTotalBuyCountChanged?.Invoke(totalCount);
    }

    /// <summary>
    /// 重新刷新所有 item 的价格和 UI
    /// </summary>
    private void RefreshAllPriceAndUI()
    {
        EffectHelper helper = HelperMgr.Instance().GetHelper<EffectHelper>();
        if (UpGradeItems == null) return;

        for (int i = 0; i < UpGradeItems.Length; i++)
        {
            UpGradeItem ui = UpGradeItems[i];
            if (ui == null) continue;

            if (ui.CoinCount != null)
            {
                int price = helper.GetValue(i, ui.BuyCount, 0);
                ui.CoinCount.text = "$" + price;
            }

            ui.RefreshUI();
        }
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}