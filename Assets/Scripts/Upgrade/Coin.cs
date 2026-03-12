using TMPro;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public TMP_Text CoinText;

    public int CoinCount { get; private set; }

    private void Start()
    {
        // UI 启动时也从存档读取一次，避免 CoinManager 还没绑定 UI
        int saved = PlayerPrefsUtil.GetInt("Coin", 0);
        UpdateCoin();
        SetCoin(saved);
    }

    public void SetCoin(int value)
    {
        CoinCount = Mathf.Max(0, value);
        UpdateCoin();
    }

    public void UpdateCoin()
    {
        if (CoinText != null)
            CoinText.text = CoinCount.ToString();
    }
}
