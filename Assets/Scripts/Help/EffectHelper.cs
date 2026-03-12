using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class OptionItem
{
    public string label;
    public int value;
}

[Serializable]
public class EffectItem
{
    public string name;
    public string desc;
    public List<OptionItem> options;
}

[Serializable]
public class EffectNode
{
    public List<EffectItem> Effect;
}

[Serializable]
public class EffectRoot
{
    public EffectNode root;
}

public class EffectHelper : HelpBase
{
    private EffectRoot config = new EffectRoot();
    public override void Init(string jsonData)
    {
        config = JsonUtility.FromJson<EffectRoot>(jsonData);
        Debug.Log("效果数据已经加载");
    }
    public int GetValue(int effectIndex, int optionIndex, int defaultValue = 0)
    {
        if (config.root == null) return defaultValue;
        if (config.root.Effect == null) return defaultValue;

        if (effectIndex < 0 || effectIndex >= config.root.Effect.Count) return defaultValue;

        var effect = config.root.Effect[effectIndex];
        if (effect.options == null) return defaultValue;

        if (optionIndex < 0 || optionIndex >= effect.options.Count) return defaultValue;

        return effect.options[optionIndex].value;
    }
    public string GetLabel(int effectIndex, int optionIndex, string defaultLabel = "")
    {
        if (config.root == null || config.root.Effect == null) return defaultLabel;
        if (effectIndex < 0 || effectIndex >= config.root.Effect.Count) return defaultLabel;

        var effect = config.root.Effect[effectIndex];
        if (effect.options == null) return defaultLabel;
        if (optionIndex < 0 || optionIndex >= effect.options.Count) return defaultLabel;

        return effect.options[optionIndex].label ?? defaultLabel;
    }
    public string GetDesc(int effectIndex)
    {
        if (effectIndex < 0 || effectIndex > config.root.Effect.Count) return "";
        return config.root.Effect[effectIndex].desc;
    }
    public override string GetJsonPath()
    {
        return "Configs/Effect";
    }
}
