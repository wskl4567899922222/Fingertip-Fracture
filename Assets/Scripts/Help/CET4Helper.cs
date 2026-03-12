using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct CET4Item
{
    public string source_file;
    public string book;
    public int count;
    public List<string> words;
}

[Serializable]
public struct CET4Root
{
    public CET4Item root; // ? 注意：不是数组
}

public class CET4Helper : HelpBase
{
    private CET4Root config;

    public override void Init(string jsonData)
    {
        config = JsonUtility.FromJson<CET4Root>(jsonData);
    }

    public override string GetJsonPath()
    {
        return "Configs/CET4";
    }

    /// <summary>通过 words 索引获取单词</summary>
    public string GetWord(int wordIndex, string defaultValue = "")
    {
        var list = config.root.words;
        if (list == null) return defaultValue;
        if (wordIndex < 0 || wordIndex >= list.Count) return defaultValue;
        return list[wordIndex] ?? defaultValue;
    }

    /// <summary>获取全部 words</summary>
    public List<string> GetWords()
    {
        return config.root.words ?? new List<string>();
    }

    /// <summary>words 数量</summary>
    public int GetWordsCount()
    {
        return config.root.words?.Count ?? 0;
    }
}