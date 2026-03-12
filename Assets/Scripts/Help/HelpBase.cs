using System;
using System.Collections.Generic;
using UnityEngine;

public class HelpBase:MonoBehaviour
{
    public virtual void Init(string jsonData)
    {

    }

    public virtual string GetJsonPath()
    {
        return "";
    }
}