/// <summary>
/// 全局常量定义
/// </summary>
public static class GameConsts
{
    // ─── 敌人长度队列划分 ───
    public const int QUEUE_A_MAX = 3;   // 量大脆皮池 1-3
    public const int QUEUE_B_MAX = 5;   // 普通侦察兵池 4-5
    public const int QUEUE_C_MAX = 7;   // 标准步兵池 6-7
    public const int QUEUE_D_MAX = 9;   // 精英卫兵池 8-9
    public const int QUEUE_E_MAX = 12;  // 巨型坦克池 10-12
    // 13+ => Boss级 队列F

    // ─── 敌人类型名称 ───
    public const string ENEMY_FODDER   = "量大脆皮";
    public const string ENEMY_SCOUT    = "普通侦察兵";
    public const string ENEMY_INFANTRY = "标准步兵";
    public const string ENEMY_ELITE    = "精英卫兵";
    public const string ENEMY_TANK     = "巨型坦克";
    public const string ENEMY_BOSS     = "Boss级怪物";

    // ─── Combo ───
    public const int COMBO_SHOW_THRESHOLD = 3; // combo >= 3 时显示

    // ─── 拼接上限 ───
    public const int MAX_CONCAT_WORDS = 4;

    // ─── 疲劳差值阈值默认值 ───
    public const int DEFAULT_MAX_REPEAT_OFFSET = 3;

    // ─── 玩家默认血量 ───
    public const int DEFAULT_PLAYER_HP = 100;

    // ─── 场景名 ───
    public const string SCENE_START       = "Start";
    public const string SCENE_BOOK_SELECT = "BookSelect";
    public const string SCENE_LEVEL_SELECT = "LevelSelect";
    public const string SCENE_FIGHT       = "FightGame";

    // ─── PlayerPrefs Key ───
    public const string KEY_COIN           = "Coin";
    public const string KEY_TOTAL_BUY      = "TotalBuyCount";
    public const string KEY_SELECTED_BOOK  = "SelectedBookId";
    public const string KEY_MAX_UNLOCKED   = "MaxUnlockedLevel";

    // ─── 技能 Key（购买等级） ───
    public const string KEY_FREEZE_LEVEL   = "Upgrade_Freeze";
    public const string KEY_AUTO_ATK_LEVEL = "Upgrade_AutoAtk";
    public const string KEY_HUNTER_LEVEL   = "Upgrade_Hunter";
    public const string KEY_NUKE_LEVEL     = "Upgrade_Nuke";
    public const string KEY_SHIELD_LEVEL   = "Upgrade_Shield";

    /// <summary>
    /// 根据字符长度获取队列索引 (0-5)
    /// </summary>
    public static int GetQueueIndex(int charLength)
    {
        if (charLength <= QUEUE_A_MAX) return 0;
        if (charLength <= QUEUE_B_MAX) return 1;
        if (charLength <= QUEUE_C_MAX) return 2;
        if (charLength <= QUEUE_D_MAX) return 3;
        if (charLength <= QUEUE_E_MAX) return 4;
        return 5;
    }

    /// <summary>
    /// 根据队列索引获取最低字符长度
    /// </summary>
    public static int GetMinLengthForQueue(int queueIndex)
    {
        switch (queueIndex)
        {
            case 0: return 1;
            case 1: return 4;
            case 2: return 6;
            case 3: return 8;
            case 4: return 10;
            case 5: return 13;
            default: return 1;
        }
    }

    /// <summary>
    /// 根据敌人类型名称获取需要的队列索引
    /// </summary>
    public static int GetQueueIndexByEnemyType(string enemyType)
    {
        switch (enemyType)
        {
            case ENEMY_FODDER:   return 0;
            case ENEMY_SCOUT:    return 1;
            case ENEMY_INFANTRY: return 2;
            case ENEMY_ELITE:    return 3;
            case ENEMY_TANK:     return 4;
            case ENEMY_BOSS:     return 5;
            default:             return 0;
        }
    }

    /// <summary>
    /// 根据队列索引获取敌人类型名称
    /// </summary>
    public static string GetEnemyTypeByQueue(int queueIndex)
    {
        switch (queueIndex)
        {
            case 0: return ENEMY_FODDER;
            case 1: return ENEMY_SCOUT;
            case 2: return ENEMY_INFANTRY;
            case 3: return ENEMY_ELITE;
            case 4: return ENEMY_TANK;
            case 5: return ENEMY_BOSS;
            default: return ENEMY_FODDER;
        }
    }
}
