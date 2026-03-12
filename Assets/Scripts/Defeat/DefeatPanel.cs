using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DefeatPanel : MonoBehaviour
{
    public Button BackMenuBtn;
    public Button RestartBtn;
    public TMP_Text KillText;
    public TMP_Text MaxComboText;
    public TMP_Text AccuracyText;
    public TMP_Text CoinCountText;
    public int killCount=0;
    public int MaxComboCount = 0;
    public float Accuracy = 0f;
    public int CoinCount = 0;
    void Start()
    {
        PlayerPrefsUtil.SetInt("Back1",0);
        PlayerPrefsUtil.SetInt("Restart", 0);
        InitData();
        BackMenuBtn.onClick.AddListener(Back);
    }
    public void InitData()
    {
        KillText.text = killCount.ToString();
        MaxComboText.text = MaxComboCount.ToString();
        AccuracyText.text = Accuracy.ToString();
        CoinCountText.text = CoinCount.ToString();
    }
    public void ReStartGame()
    {
        if (PlayerPrefsUtil.GetInt("Restart")==0)
        {
            PlayerPrefsUtil.SetInt("Restart", 1);
            SceneManager.LoadSceneAsync("FightGame");
        }
        
    }
    public void Back()
    {
        if(PlayerPrefsUtil.GetInt("Back1")==0)
        {
            PlayerPrefsUtil.SetInt("Back1", 1);
            SceneManager.LoadSceneAsync("Start");
        }
       

    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
