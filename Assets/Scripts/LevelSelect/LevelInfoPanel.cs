using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public class LevelInfoPanel : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text LevelTitle;     
    public TMP_Text ChapterText;    
    public TMP_Text StarText;       
    public TMP_Text TargetText;    
    public TMP_Text EnemyText;      

    public void Show(Level level, bool isBoss)
    {
        if (level == null) return;

        if (LevelTitle) LevelTitle.text = $"LEVEL {level.level:00}";
        if (ChapterText) ChapterText.text = $"CHAPTER {level.chapter:00}";
        if (StarText) StarText.text = BuildStars(level.difficulty_star);

        
        if (TargetText ) TargetText .text = $"{level.name}";

        if (EnemyText) EnemyText.text = BuildEnemyDesc(level);
    }

    private string BuildStars(int star)
    {
        star = Mathf.Clamp(star, 0, 5);
        var sb = new StringBuilder();
        for (int i = 0; i < 5; i++) sb.Append(i < star ? "¡ï" : "¡î");
        return sb.ToString();
    }



    private string BuildEnemyDesc(Level level)
    {
        if (level == null) return "";

        HashSet<string> set = new HashSet<string>();

        CollectEnemy(set, level.enemy_1);
        CollectEnemy(set, level.enemy_2);
        CollectEnemy(set, level.enemy_3);

        StringBuilder sb = new StringBuilder();
        int i = 0;
        foreach (var e in set)
        {
            if (i++ > 0) sb.Append(" / ");
            sb.Append(e);
        }
        return sb.ToString();


       
    }
    private void CollectEnemy(HashSet<string> set, EnemyWave wave)
    {
        if (wave == null || wave.config == null) return;

        foreach (var e in wave.config)
        {
            if (!string.IsNullOrEmpty(e.enemy))
                set.Add(e.enemy);
        }
    }



}
