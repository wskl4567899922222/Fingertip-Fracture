using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class MyEditor : MonoBehaviour
{
    [MenuItem("MyEditor/ClearData_PlayerPrefs")]
    public static void ClearData_PlayerPrefs()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.SetFloat("TimeSpent", 0.0f);
     
        Debug.Log("ClearData_PlayerPrefs Successd");
    }
}
