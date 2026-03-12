using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PausePanel : MonoBehaviour
{
    public Button ReStartBtn;
    public Button ContinueBtn;
    public Button BackBtn;
    void Start()
    {
        ContinueBtn.onClick.AddListener(Continue);
        BackBtn.onClick.AddListener(BackMain);
        ReStartBtn.onClick.AddListener(ReStart);
    }
    public void ReStart()
    {
        this.gameObject.SetActive(false);
        GameManager.Instance.ResumeGame();
        SceneManager.LoadSceneAsync(GameConsts.SCENE_FIGHT);
    }
    public void BackMain()
    {
        this.gameObject.SetActive(false);
        GameManager.Instance.ResumeGame();
        SceneManager.LoadSceneAsync(GameConsts.SCENE_START);
    }
    public void Continue()
    {
        this.gameObject.SetActive(false);
        GameManager.Instance.ResumeGame();
    }
   
    void Update()
    {
        
    }
}
