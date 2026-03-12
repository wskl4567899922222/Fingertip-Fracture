using UnityEngine;

/// <summary>
/// UpgradeDataManager: manages upgrade level persistence and cost queries.
/// Upgrade definitions (from the design doc):
///   - Freeze (全屏冰冻): levels 1-5, costs 10/100/200/300/400
///   - AutoAttack (自动强发): levels 1-5, costs 10/100/200/300/400
///   - Hunter (猎人协议): levels 1-3, costs 200/400/800
///   - Nuke (全屏核爆): levels 1-3, costs 100/200/300
///   - Shield (防火墙护盾): levels 1-4, costs 50/100/200/300
/// </summary>
public class UpgradeDataManager : MonoBehaviour
{
    public static UpgradeDataManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // ─── Freeze ───
    private static readonly int[] FreezeCosts = { 10, 100, 200, 300, 400 };
    public int GetFreezeLevel() => PlayerPrefsUtil.GetInt(GameConsts.KEY_FREEZE_LEVEL, 0);
    public int GetFreezeMaxLevel() => FreezeCosts.Length;
    public int GetFreezeCost(int level) => level >= 0 && level < FreezeCosts.Length ? FreezeCosts[level] : -1;
    public bool UpgradeFreeze()
    {
        int lv = GetFreezeLevel();
        if (lv >= GetFreezeMaxLevel()) return false;
        int cost = GetFreezeCost(lv);
        if (!CoinManager.Instance.TrySubCoin(cost)) return false;
        PlayerPrefsUtil.SetInt(GameConsts.KEY_FREEZE_LEVEL, lv + 1);
        return true;
    }

    // ─── Auto Attack ───
    private static readonly int[] AutoAtkCosts = { 10, 100, 200, 300, 400 };
    public int GetAutoAtkLevel() => PlayerPrefsUtil.GetInt(GameConsts.KEY_AUTO_ATK_LEVEL, 0);
    public int GetAutoAtkMaxLevel() => AutoAtkCosts.Length;
    public int GetAutoAtkCost(int level) => level >= 0 && level < AutoAtkCosts.Length ? AutoAtkCosts[level] : -1;
    public bool UpgradeAutoAtk()
    {
        int lv = GetAutoAtkLevel();
        if (lv >= GetAutoAtkMaxLevel()) return false;
        int cost = GetAutoAtkCost(lv);
        if (!CoinManager.Instance.TrySubCoin(cost)) return false;
        PlayerPrefsUtil.SetInt(GameConsts.KEY_AUTO_ATK_LEVEL, lv + 1);
        return true;
    }

    // ─── Hunter Protocol ───
    private static readonly int[] HunterCosts = { 200, 400, 800 };
    public int GetHunterLevel() => PlayerPrefsUtil.GetInt(GameConsts.KEY_HUNTER_LEVEL, 0);
    public int GetHunterMaxLevel() => HunterCosts.Length;
    public int GetHunterCost(int level) => level >= 0 && level < HunterCosts.Length ? HunterCosts[level] : -1;
    public bool UpgradeHunter()
    {
        int lv = GetHunterLevel();
        if (lv >= GetHunterMaxLevel()) return false;
        int cost = GetHunterCost(lv);
        if (!CoinManager.Instance.TrySubCoin(cost)) return false;
        PlayerPrefsUtil.SetInt(GameConsts.KEY_HUNTER_LEVEL, lv + 1);
        return true;
    }

    // ─── Nuke ───
    private static readonly int[] NukeCosts = { 100, 200, 300 };
    public int GetNukeLevel() => PlayerPrefsUtil.GetInt(GameConsts.KEY_NUKE_LEVEL, 0);
    public int GetNukeMaxLevel() => NukeCosts.Length;
    public int GetNukeCost(int level) => level >= 0 && level < NukeCosts.Length ? NukeCosts[level] : -1;
    public bool UpgradeNuke()
    {
        int lv = GetNukeLevel();
        if (lv >= GetNukeMaxLevel()) return false;
        int cost = GetNukeCost(lv);
        if (!CoinManager.Instance.TrySubCoin(cost)) return false;
        PlayerPrefsUtil.SetInt(GameConsts.KEY_NUKE_LEVEL, lv + 1);
        return true;
    }

    // ─── Shield ───
    private static readonly int[] ShieldCosts = { 50, 100, 200, 300 };
    public int GetShieldLevel() => PlayerPrefsUtil.GetInt(GameConsts.KEY_SHIELD_LEVEL, 0);
    public int GetShieldMaxLevel() => ShieldCosts.Length;
    public int GetShieldCost(int level) => level >= 0 && level < ShieldCosts.Length ? ShieldCosts[level] : -1;
    public bool UpgradeShield()
    {
        int lv = GetShieldLevel();
        if (lv >= GetShieldMaxLevel()) return false;
        int cost = GetShieldCost(lv);
        if (!CoinManager.Instance.TrySubCoin(cost)) return false;
        PlayerPrefsUtil.SetInt(GameConsts.KEY_SHIELD_LEVEL, lv + 1);
        return true;
    }
}
