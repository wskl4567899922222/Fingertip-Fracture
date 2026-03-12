using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public struct DifficultItem
{
    public int StarRating;
    public float Coefficient;
}
[Serializable]
public class DifficultRoot
{
    public List<DifficultItem> root;
}
public class DifficultHelper : HelpBase
{
    private DifficultRoot config = new DifficultRoot();
    public override void Init(string jsonData)
    {
        config = JsonUtility.FromJson<DifficultRoot>(jsonData);
    }
    public override string GetJsonPath()
    {
        return "Configs/Difficult";
    }
    public float GetCoefficientByStarRating(int count)
    {
        
        for(int i=0;i<config.root.Count;i++)
        {
            int index = i;
            if(count==config.root[index].StarRating)
            {
                return config.root[index].Coefficient;
            }
        }
        return 0;
    }
}
