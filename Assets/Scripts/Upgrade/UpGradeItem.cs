using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpGradeItem : MonoBehaviour
{
    public Button BuyBtn;
    public TMP_Text CoinCount;

    public Sprite normal;
    public Sprite now;
    public Sprite completed;

    public Image Max;
    public Image Completed;
    public BuyGroup BuyGroup;
    public GameObject Cost;

    [Header("存档")]
    public string SaveKey;
    public int BuyCount;

    [HideInInspector]
    public int ItemIndex;

    // 外部判断：是否允许购买（比如金币是否足够）
    public Func<UpGradeItem, bool> CanBuyHandler;

    // 通知外部：本 item 成功购买了一次
    public event Action<UpGradeItem> OnBought;

    private void Awake()
    {
        if (BuyBtn != null)
        {
            BuyBtn.onClick.AddListener(OnBuyClicked);
        }
    }

    private void OnDestroy()
    {
        if (BuyBtn != null)
        {
            BuyBtn.onClick.RemoveListener(OnBuyClicked);
        }
    }

    private void Start()
    {
        LoadBuyCount();

        if (BuyGroup != null)
        {
            BuyGroup.SetBoughtCount(BuyCount);
        }

        RefreshUI();
    }

    /// <summary>
    /// 如果 Inspector 没填 SaveKey，则自动生成一个
    /// </summary>
    public void InitSaveKey(int index)
    {
        ItemIndex = index;

        if (string.IsNullOrEmpty(SaveKey))
        {
            SaveKey = "UpgradeItem_BuyCount_" + index;
        }
    }

    /// <summary>
    /// 读取购买次数
    /// </summary>
    public void LoadBuyCount()
    {
        if (string.IsNullOrEmpty(SaveKey)) return;

        BuyCount = PlayerPrefsUtil.GetInt(SaveKey, 0);
    }

    /// <summary>
    /// 保存购买次数
    /// </summary>
    public void SaveBuyCount()
    {
        if (string.IsNullOrEmpty(SaveKey)) return;

        PlayerPrefsUtil.SetInt(SaveKey, BuyCount);
    }

    private void OnBuyClicked()
    {
        if (BuyGroup == null) return;

        // 已满级，直接返回
        if (BuyGroup.IsMax()) return;

        // 先让外部判断是否允许购买（比如是否够钱）
        if (CanBuyHandler != null)
        {
            bool canBuy = CanBuyHandler.Invoke(this);
            if (!canBuy)
            {
                return;
            }
        }

        // 真正执行购买
        bool ok = BuyGroup.BuyNext();
        if (!ok) return;

        RefreshUI();

        // 成功后通知外部
        OnBought?.Invoke(this);
    }

    public void RefreshUI()
    {
        int bought = (BuyGroup != null) ? BuyGroup.GetBoughtCount() : BuyCount;
        bool isMax = (BuyGroup != null) ? BuyGroup.IsMax() : false;

        if (Max != null)
        {
            Max.gameObject.SetActive(isMax);
        }

        if (Completed != null)
        {
            Completed.gameObject.SetActive(isMax);
        }

        if (Cost != null)
        {
            Cost.SetActive(!isMax);
        }

        if (BuyBtn != null)
        {
            BuyBtn.interactable = !isMax;

            Image btnImg = BuyBtn.GetComponent<Image>();
            if (btnImg != null)
            {
                if (isMax)
                {
                    btnImg.sprite = completed;
                }
                else if (bought == 0)
                {
                    btnImg.sprite = normal;
                }
                else
                {
                    btnImg.sprite = now;
                }
            }
        }
    }
}