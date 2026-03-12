// Assets/Scripts/Utils/PlayerPrefsUtil.cs
using System;
using UnityEngine;

public static class PlayerPrefsUtil
{
    // ===== 基础类型 =====
    public static void SetInt(string key, int value)
    {
        PlayerPrefs.SetInt(key, value);
        PlayerPrefs.Save();
    }

    public static int GetInt(string key, int defaultValue = 0)
    {
        return PlayerPrefs.GetInt(key, defaultValue);
    }

    public static void SetFloat(string key, float value)
    {
        PlayerPrefs.SetFloat(key, value);
        PlayerPrefs.Save();
    }

    public static float GetFloat(string key, float defaultValue = 0f)
    {
        return PlayerPrefs.GetFloat(key, defaultValue);
    }

    public static void SetString(string key, string value)
    {
        PlayerPrefs.SetString(key, value ?? string.Empty);
        PlayerPrefs.Save();
    }

    public static string GetString(string key, string defaultValue = "")
    {
        return PlayerPrefs.GetString(key, defaultValue);
    }

    // ===== 扩展类型：bool =====
    public static void SetBool(string key, bool value)
    {
        PlayerPrefs.SetInt(key, value ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static bool GetBool(string key, bool defaultValue = false)
    {
        if (!PlayerPrefs.HasKey(key)) return defaultValue;
        return PlayerPrefs.GetInt(key) == 1;
    }

    // ===== 任意对象（用 JSON 存储）=====
    // T 必须是可被 JsonUtility 序列化的类型（字段为 public 或 [SerializeField]）
    public static void SetObject<T>(string key, T obj)
    {
        string json = JsonUtility.ToJson(obj ?? Activator.CreateInstance<T>());
        PlayerPrefs.SetString(key, json);
        PlayerPrefs.Save();
    }

    public static T GetObject<T>(string key, T defaultValue = default)
    {
        if (!PlayerPrefs.HasKey(key))
            return defaultValue;

        string json = PlayerPrefs.GetString(key);
        try
        {
            return JsonUtility.FromJson<T>(json);
        }
        catch (Exception e)
        {
            
            return defaultValue;
        }
    }

    // 尝试取对象（不抛异常）
    public static bool TryGetObject<T>(string key, out T value)
    {
        value = default;
        if (!PlayerPrefs.HasKey(key)) return false;
        string json = PlayerPrefs.GetString(key);
        try
        {
            value = JsonUtility.FromJson<T>(json);
            return true;
        }
        catch { return false; }
    }

    // ===== 工具方法 =====
    public static bool HasKey(string key) => PlayerPrefs.HasKey(key);

    public static void DeleteKey(string key)
    {
        if (PlayerPrefs.HasKey(key))
        {
            PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
        }
    }

    public static void DeleteAll()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }
}
