using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;


[Serializable]
public struct BookItem
{
    public string Name;
    public int WordCount;
    public string difficult;
    public string condition;
}
[Serializable]
public struct BookRoot
{
    public BookItem[] root;
}

public class BookHelper : HelpBase
{
    private BookRoot config = new BookRoot();
    public override void Init(string jsonData)
    {
        config = JsonUtility.FromJson<BookRoot>(jsonData);
        Debug.Log("book ˝æ›“¿æ…º”‘ÿ");
    }
    public int GetWordCountByName(string name)
    {
        for(int i=0;i<config.root.Length;i++)
        {
            int index = i;
            if(config.root[index].Name==name)
            {
                return config.root[index].WordCount;
            }
        }
        return 0;
    }
    public string GetConditionByName(string name)
    {
        for (int i = 0; i < config.root.Length; i++)
        {
            int index = i;
            if (config.root[index].Name == name)
            {
                return config.root[index].condition;
            }
        }
        return "";
    }
    public string GetDifficultByIndex(int index)
    {
        if (index < 0 || index > config.root.Length) return "";
        return config.root[index].difficult;
    }
    public string GetNameByIndex(int index)
    {
        if (index < 0 || index > config.root.Length) return "";
        return config.root[index].Name;
    }
    public int  GetLength()
    {
        return config.root.Length;
    }
    public override string GetJsonPath()
    {
        return "Configs/Book";
    }
}
