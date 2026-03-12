using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// GameManager: global singleton managing game state, pause, scene transitions, login state.
/// </summary>
public class GameManager : MonoBehaviour
{
    private static GameManager _instance;

    // Game state
    public bool isGamePaused = false;
    public bool isLoggedIn = false;

    // Player session data
    public string CurrentBookId = "CET-4";
    public int CurrentLevelIndex = 0;

    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<GameManager>();
                if (_instance == null)
                {
                    GameObject managerObject = new GameObject("GameManager");
                    _instance = managerObject.AddComponent<GameManager>();
                }
            }
            return _instance;
        }
    }

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        HelperMgr.Instance().ConfigHelper(() => { Debug.Log("Data loading complete"); });
        DontDestroyOnLoad(gameObject);

        // Load login state
        isLoggedIn = PlayerPrefsUtil.GetBool("IsLoggedIn", false);
        CurrentBookId = PlayerPrefsUtil.GetString(GameConsts.KEY_SELECTED_BOOK, "CET-4");
    }

    // ─── Pause / Resume ───
    public void PauseGame()
    {
        if (!isGamePaused)
        {
            isGamePaused = true;
            Time.timeScale = 0;
            GameEvents.OnGamePausedChanged?.Invoke(true);
            Debug.Log("Game Paused");
        }
    }

    public void ResumeGame()
    {
        if (isGamePaused)
        {
            isGamePaused = false;
            Time.timeScale = 1;
            GameEvents.OnGamePausedChanged?.Invoke(false);
            Debug.Log("Game Resumed");
        }
    }

    // ─── Login ───
    public void Login()
    {
        isLoggedIn = true;
        PlayerPrefsUtil.SetBool("IsLoggedIn", true);
    }

    public void Logout()
    {
        isLoggedIn = false;
        PlayerPrefsUtil.SetBool("IsLoggedIn", false);
    }

    // ─── Book selection ───
    public void SelectBook(string bookId)
    {
        CurrentBookId = bookId;
        PlayerPrefsUtil.SetString(GameConsts.KEY_SELECTED_BOOK, bookId);
    }

    // ─── Scene navigation ───
    public void GoToStart()
    {
        ResumeGame();
        SceneManager.LoadScene(GameConsts.SCENE_START);
    }

    public void GoToBookSelect()
    {
        SceneManager.LoadScene(GameConsts.SCENE_BOOK_SELECT);
    }

    public void GoToLevelSelect()
    {
        SceneManager.LoadScene(GameConsts.SCENE_LEVEL_SELECT);
    }

    public void GoToFight(int levelIndex)
    {
        GameText.GameIndex = levelIndex;
        CurrentLevelIndex = levelIndex;
        SceneManager.LoadScene(GameConsts.SCENE_FIGHT);
    }
}
