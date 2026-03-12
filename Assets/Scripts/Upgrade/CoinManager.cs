using UnityEngine;

public class CoinManager : MonoBehaviour
{
    private static CoinManager _Instance;
    public static CoinManager Instance
    {
        get
        {
            if (_Instance == null)
            {
                _Instance = FindObjectOfType<CoinManager>();
                if (_Instance == null)
                {
                    GameObject go = new GameObject("CoinManager");
                    _Instance = go.AddComponent<CoinManager>();
                }
            }
            return _Instance;
        }
    }

    [Header("UI 组件（场景里挂 Coin 脚本）")]
    public Coin Coin;

    private const string KEY_COIN = "Coin";

    private void Awake()
    {
        if (_Instance != null && _Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        int saved = PlayerPrefsUtil.GetInt(KEY_COIN, 0);

        if (Coin != null)
        {
            Coin.SetCoin(saved);
        }
        else
        {
            PlayerPrefsUtil.SetInt(KEY_COIN, saved);
        }
    }

    public int GetCoin()
    {
        return PlayerPrefsUtil.GetInt(KEY_COIN, 0);
    }

    public bool HasEnoughCoin(int count)
    {
        if (count <= 0) return true;
        return GetCoin() >= count;
    }

    public void AddCoin(int count)
    {
        if (count <= 0) return;

        int cur = GetCoin();
        cur += count;

        PlayerPrefsUtil.SetInt(KEY_COIN, cur);

        if (Coin != null)
        {
            Coin.SetCoin(cur);
        }
    }

    public bool TrySubCoin(int count)
    {
        if (count <= 0) return true;

        int cur = GetCoin();
        if (cur < count) return false;

        cur -= count;

        PlayerPrefsUtil.SetInt(KEY_COIN, cur);

        if (Coin != null)
        {
            Coin.SetCoin(cur);
        }

        return true;
    }
}