using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;


[Serializable]
public struct DefaultWordItem
{
    public string word;
    public int length;
    public string recommended_monster_type;
    public string tag;
}
[Serializable]
public struct DefaultWordRoot
{
    public DefaultWordItem[] root;
}

public class DefaultWordHelper : HelpBase
{
    private DefaultWordRoot config = new DefaultWordRoot();
    public override string GetJsonPath()
    {
        return "Configs/DefaultWord";
    }
    public override void Init(string jsonData)
    {
        config = JsonUtility.FromJson<DefaultWordRoot>(jsonData);
        Debug.Log("defaultword“—æ≠º”‘ÿ");
    }
    public string GetWordByIndex(int index)
    {
        if (index < 0 || index > config.root.Length) return "";
        return config.root[index].word;
    }
    public int GetWordLengthByIndex(int index)
    {
        if (index < 0 || index > config.root.Length) return 0;

        return config.root[index].length;
    }
    public string GetTypeByIndex(int index)
    {
        if (index < 0 || index > config.root.Length) return "";
        return config.root[index].recommended_monster_type;
    }
}
