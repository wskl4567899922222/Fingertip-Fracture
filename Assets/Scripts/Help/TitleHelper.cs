using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public struct TitleItem
{
    public int Title_min;
    public int Title_max;
    public string Title;
}
[Serializable]
public class TitleRoot
{
    public List<TitleItem> root;
}

public class TitleHelper : HelpBase
{
    private TitleRoot config = new TitleRoot();
    private List<TitleItem> items = new List<TitleItem>();
    public override void Init(string jsonData)
    {
        config = JsonUtility.FromJson<TitleRoot>(jsonData);
        items.AddRange(config.root);
        Debug.Log("称号数据已经加载");
    }
    public string GetTitleByCount(int count)
    {
        for(int i=0;i<items.Count;i++)
        {
            int index = i;
            if(count>=items[index].Title_min&&count<=items[index].Title_max)
            {
                return items[index].Title;
            }
        }
        return "";
    }
   
    public override string GetJsonPath()
    {
        return "Configs/Title";
    }
}
