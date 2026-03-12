using System;

public static class GameEvents
{
    // ─── 升级/商店 ───
    public static Action<int> OnTotalBuyCountChanged;

    // ─── 战斗事件 ───


    /// <summary>敌人到达玩家 (伤害值)</summary>
    public static Action<float> OnEnemyReachedPlayer;

    /// <summary>玩家血量变化 (当前HP, 最大HP)</summary>
    public static Action<float, float> OnPlayerHPChanged;

    /// <summary>Combo变化 (当前combo)</summary>
    public static Action<int> OnComboChanged;

    /// <summary>输入正确字符</summary>
    public static Action<char> OnCorrectInput;

    /// <summary>输入错误</summary>
    public static Action OnWrongInput;

    /// <summary>单词完整拼写成功 (单词)</summary>
    public static Action<string> OnWordCompleted;



    /// <summary>关卡通关</summary>
    public static Action OnLevelCleared;

    /// <summary>关卡失败 (玩家死亡)</summary>
    public static Action OnLevelFailed;

    /// <summary>波次开始 (波次索引 0,1,2)</summary>
    public static Action<int> OnWaveStarted;

    /// <summary>波次结束 (波次索引)</summary>
    public static Action<int> OnWaveEnded;

    /// <summary>金币变化 (当前金币)</summary>
    public static Action<int> OnCoinChanged;

    /// <summary>冰冻技能触发 (持续秒数)</summary>
    public static Action<float> OnFreezeActivated;

    /// <summary>核爆技能触发</summary>
    public static Action OnNukeActivated;

    /// <summary>游戏暂停/恢复 (是否暂停)</summary>
    public static Action<bool> OnGamePausedChanged;
}