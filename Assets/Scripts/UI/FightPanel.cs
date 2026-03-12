using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// FightPanel: main battle UI panel.
/// Contains pause, input display, combo, health bar, wave info, settlement overlay.
/// </summary>
public class FightPanel : MonoBehaviour
{
    [Header("Pause")]
    public GameObject PausePanel;
    public Button PauseButton;



    [Header("Input Display")]
    public TMP_Text CurrentWordText;
    public TMP_Text InputText;

    [Header("Combo")]
    public TMP_Text ComboText;
    public GameObject ComboGroup;

    [Header("Health")]
    public Slider HPBar;
    public TMP_Text HPText;

    [Header("Wave Info")]
    public TMP_Text WaveText;

    [Header("Level Info")]
    public TMP_Text LevelNameText;

    void Start()
    {
        if (PauseButton != null)
            PauseButton.onClick.AddListener(Pause);

        // Hide settlement at start
        

        // Show level name
        if (LevelNameText != null)
        {
            int idx = GameText.GameIndex >= 0 ? GameText.GameIndex : 0;
            var lh = HelperMgr.Get<LevelHelper>();
            if (lh != null && idx < lh.GetCount())
            {
                var lv = lh.GetLevelByIndex(idx);
                if (lv != null) LevelNameText.text = lv.name;
            }
        }
    }

    void OnEnable()
    {
        GameEvents.OnComboChanged += UpdateCombo;
        GameEvents.OnPlayerHPChanged += UpdateHP;
        GameEvents.OnWaveStarted += UpdateWave;
     
       
        GameEvents.OnWordCompleted += OnWordCompleted;
    }

    void OnDisable()
    {
        GameEvents.OnComboChanged -= UpdateCombo;
        GameEvents.OnPlayerHPChanged -= UpdateHP;
        GameEvents.OnWaveStarted -= UpdateWave;
       
      
        GameEvents.OnWordCompleted -= OnWordCompleted;
    }

    public void Pause()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.PauseGame();
        if (PausePanel != null)
            PausePanel.gameObject.SetActive(true);
    }

    private void UpdateCombo(int combo)
    {
        bool show = combo >= GameConsts.COMBO_SHOW_THRESHOLD;
        if (ComboGroup != null) ComboGroup.SetActive(show);
        if (ComboText != null && show) ComboText.text = " X" + combo;
    }

    private void UpdateHP(float current, float max)
    {
        if (HPBar != null) { HPBar.maxValue = max; HPBar.value = current; }
        if (HPText != null) HPText.text = Mathf.CeilToInt(current) + "/" + Mathf.CeilToInt(max);
    }

    private void UpdateWave(int waveIndex)
    {
        if (WaveText != null) WaveText.text = "WAVE " + (waveIndex + 1);
    }

  

    private void OnWordCompleted(string word)
    {
        if (CurrentWordText != null) CurrentWordText.text = "";
        if (InputText != null) InputText.text = "";
    }

  

    void Update()
    {
        // Sync input text display
       
    }
}
