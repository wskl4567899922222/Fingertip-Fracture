using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelectPanel : MonoBehaviour
{
    public Button BackBtn;
    void Start()
    {
        BackBtn.onClick.AddListener(Back);
    }
    public void Back()
    {
        SceneManager.LoadSceneAsync("Start");
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
