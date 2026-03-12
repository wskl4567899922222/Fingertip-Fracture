using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct EnemyConfig
{
    public string enemy;
    public float Probability;
}

[Serializable]
public class EnemyWave
{
    public string time;
    public float total_price;
    public List<EnemyConfig> config;
}

[Serializable]
public class Level
{
    public int level;
    public string name;
    public int difficulty_star;
    public int chapter;
    public EnemyWave enemy_1;
    public EnemyWave enemy_2;
    public EnemyWave enemy_3;
}

[Serializable]
public class LevelRoot
{
    public List<Level> root;
}

public class LevelHelper : HelpBase
{
    private LevelRoot config = new LevelRoot();

    public override void Init(string jsonData)
    {
        // 将传入的JSON数据反序列化为LevelRoot对象
        config = JsonUtility.FromJson<LevelRoot>(jsonData);
        Debug.Log("关卡数据已经加载");
    }

    public override string GetJsonPath()
    {
        return "Configs/Level"; // 这个路径将指向你的关卡配置文件
    }
    public int GetCount()
    {
        return (config != null && config.root != null) ? config.root.Count : 0;
    }

    public Level GetLevelByIndex(int index)
    {
        if (index >= 0 && index < config.root.Count)
        {
            return config.root[index];
        }
        else
        {
            Debug.LogError("Invalid level index");
            return null;
        }
    }
}
