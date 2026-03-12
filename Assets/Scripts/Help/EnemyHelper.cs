using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public struct EnemyItem
{
    public int character_min;                 // Minimum character range
    public int character_max;                 // Maximum character range
    public string speed_level;                // Speed level (e.g., "极快 (SS)")
    public float speed_coefficientmin;        // Minimum speed coefficient
    public float speed_coefficientmax;        // Maximum speed coefficient
    public float damage_weight;               // Damage weight
    public string recommended_monster_type;    // Recommended monster type
    public int coin;                         // Coin reward
}
[Serializable]
public class EnemyRoot
{
    public List<EnemyItem> root;  // This will hold the list of enemy items
}


public class EnemyHelper : HelpBase
{
    private EnemyRoot _config;              // Holds the parsed JSON data
    private List<EnemyItem> _allEnemies = new List<EnemyItem>(); // Flattened list for easy access
    public List<EnemyItem> GetAllEnemies()
    {
        return _allEnemies;
    }

    // Example method to get an enemy item based on the character range
    public EnemyItem? GetEnemyByRange(int characterCount)
    {
        foreach (var enemy in _allEnemies)
        {
            if (characterCount >= enemy.character_min && characterCount <= enemy.character_max)
            {
                return enemy; // Return the matched enemy item
            }
        }
        return null; // Return null if no match is found
    }

    // Example method to get the coin reward for a specific character range
    public int GetCoinReward(int characterCount)
    {
        var enemy = GetEnemyByRange(characterCount);
        if (enemy.HasValue)
        {
            return enemy.Value.coin;
        }
        return 0; // Return 0 if no enemy is found for the range
    }

    // Override the Init method from HelpBase to use the JSON data
    public override void Init(string jsonData)
    {
        _config = JsonUtility.FromJson<EnemyRoot>(jsonData);
        _allEnemies.Clear();

        if (_config?.root != null)
        {
            _allEnemies.AddRange(_config.root);
        }
        Debug.Log("敌人数据已经获取");
    }

    // Override the GetJsonPath method to return the path of the JSON data
    public override string GetJsonPath()
    {
        return "Configs/Enemy"; // This is an example, modify according to where your JSON is located
    }
}
