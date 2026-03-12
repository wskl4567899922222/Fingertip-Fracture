using System;
using System.Collections.Generic;
using UnityEngine;

public class HelperMgr
{

    public static HelperMgr _instance = null;

    public Dictionary<string, HelpBase> config = new Dictionary<string, HelpBase>();

    List<string> configKey;

    int readyCnt = 0;

    Action InitFinishCall = null;

    HelperMgr()
    {
        InputHelper();
    }

    public static T Get<T>()
    {
        return Instance().GetHelper<T>();
    }

    public static HelperMgr Instance()
    {
        _instance ??= new HelperMgr();
        return _instance;
    }

    public T GetHelper<T>()
    {
        var tObj = typeof(T);
        var data = Instance().config[tObj.Name];
        return (T)(object)data;
    }

   

   

    public void InputHelper()
    {
        readyCnt = 0;
        var _EnemyHelper = new EnemyHelper();
        config.Add(typeof(EnemyHelper).Name,_EnemyHelper);
        var _TitleHelper = new TitleHelper();
        config.Add(typeof(TitleHelper).Name, _TitleHelper);
        var _DifficultHelper = new DifficultHelper();
        config.Add(typeof(DifficultHelper).Name, _DifficultHelper);
        var _LevelHelper = new LevelHelper();
        config.Add(typeof(LevelHelper).Name, _LevelHelper);
        var _EffectHelper = new EffectHelper();
        config.Add(typeof(EffectHelper).Name,_EffectHelper);
        var _DefaultWordHelper = new DefaultWordHelper();
        config.Add(typeof(DefaultWordHelper).Name, _DefaultWordHelper);
        var _BookHelper = new BookHelper();
        config.Add(typeof(BookHelper).Name, _BookHelper);
        configKey = new List<string>(config.Keys);
    }

    public void RunLoadJson()
    {
        if (readyCnt >= configKey.Count)
        {
            InitFinishCall?.Invoke();
            return;
        }

        var configName = configKey[readyCnt];
        Action<string> itemCall = (jsonData) =>
        {
            config[configName].Init(jsonData);

            var isNext = NextLoadJson();

            if (!isNext)
            {
                InitFinishCall?.Invoke();
            }
            else
            {
                RunLoadJson();
            }
        };

        var jsonPath = config[configName].GetJsonPath();

        // Load the JSON data from Resources
        TextAsset jsonData = Resources.Load<TextAsset>(jsonPath); // Load JSON from Resources folder

        if (jsonData != null)
        {
            itemCall?.Invoke(jsonData.text);
        }
        else
        {
           
        }
    }


    public bool NextLoadJson()
    {
        readyCnt++;

        if (readyCnt == config.Count)
        {
            //�����
            return false;
        }

        return true;
    }

    /// <summary>
    /// 加载数据初始化
    /// </summary>
    /// <param name="finishCall"></param>
    public void ConfigHelper(Action finishCall)
    {
        readyCnt = 0;
        InitFinishCall = finishCall;


#if UNITY_EDITOR
        foreach (var item in configKey)
        {
            var name = item;
            var path = config[name].GetJsonPath();

            path = path.Replace(".json", "");
            var jsonData = Resources.Load<TextAsset>(path);
            config[name].Init(jsonData.text);
        }

        InitFinishCall.Invoke();

#elif UNITY_STANDALONE_WIN
        foreach (var item in configKey)
        {
            var name = item;

            Action<string> itemCall = (jsonData) =>
            {
                config[name].Init(jsonData);

                var isNext = NextLoadJson();

                if (!isNext)
                {
                    //�����
                    InitFinishCall.Invoke();
                }
            };

            var jsonPath = config[name].GetJsonPath();
            PlatformMgr.Instance().LoadJson(jsonPath, itemCall);
        }
#else
        foreach (var item in configKey)
        {
            var name = item;
            var path = config[name].GetJsonPath();

            path = path.Replace(".json", "");
            var jsonData = Resources.Load<TextAsset>(path);
            config[name].Init(jsonData.text);
        }

        InitFinishCall.Invoke();
#endif


    }


}
