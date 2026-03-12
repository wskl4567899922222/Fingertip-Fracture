using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VictoryPanel : MonoBehaviour
{
    public TMP_Text KillCountText;
    public TMP_Text MaxComboText;
    public TMP_Text AccuracyText;
    public TMP_Text CoinText;
    public Button BackMenuBtn;
    public Button NextBtn;
    public int killCount = 0;
    public int MaxComboCount = 0;
    public float Accuracy = 0f;
    public int CoinCount = 0;
    void Start()
    {
        PlayerPrefsUtil.SetInt("BackMenu", 0);
        PlayerPrefsUtil.SetInt("Next", 0);
        InitData();
        NextBtn.onClick.AddListener(NextGame);
        BackMenuBtn.onClick.AddListener(BackMenu);
    }
    public void InitData()
    {
        KillCountText.text = killCount.ToString();
        MaxComboText.text = MaxComboCount.ToString();
        AccuracyText.text = Accuracy.ToString();
       CoinText.text = CoinCount.ToString();
    }
    public void BackMenu()
    {
        if (PlayerPrefsUtil.GetInt("BackMenu")==0)
        {
            PlayerPrefsUtil.SetInt("BackMenu", 1);
            SceneManager.LoadSceneAsync("Start");
        }
    }
    public void NextGame()
    {
        if (PlayerPrefsUtil.GetInt("Next")==0)
        {
            PlayerPrefsUtil.SetInt("Next", 1);
            GameText.GameIndex = GameText.GameIndex + 1;
            SceneManager.LoadSceneAsync("FightGame");
        }
       
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
