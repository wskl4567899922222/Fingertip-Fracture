using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelItem : MonoBehaviour
{
    public Image backgroundImage;
    public Button LevelBtn;

    public TMP_Text LevelNumberText;   // ¿ÉÑ¡
    public TMP_Text LevelNameText;
    public Sprite lockedBackground;
    public Sprite unlockedBackground;
    public Sprite selectedBackground;
    public Sprite bossBackground;
    public GameObject BossBadge;
    public bool isUnlocked;
    public bool isSelected;
    public bool isBossLevel;

    private int _levelNumber; // 1-based
    private System.Action<int> _onClick;
    private string levelName;
    public void Bind(int levelNumber, string name,bool unlocked, bool isBoss, System.Action<int> onClick)
    {
        _levelNumber = levelNumber;
        isUnlocked = unlocked;
        isBossLevel = isBoss;
        _onClick = onClick;
        levelName = name;
        if (LevelNumberText) LevelNumberText.text = levelNumber.ToString("00");
        if (LevelNameText) LevelNameText.text = levelName;
        if (BossBadge) BossBadge.SetActive(isBoss);
        if (LevelBtn)
        {
            LevelBtn.onClick.RemoveAllListeners();
            LevelBtn.onClick.AddListener(() =>
            {
                if (!isUnlocked) return;
                _onClick?.Invoke(_levelNumber);
            });
        }

        UpdateLevelState();
    }

    public void UpdateLevelState()
    {
        if (isBossLevel)
            backgroundImage.sprite = bossBackground;
        else if (isSelected)
            backgroundImage.sprite = selectedBackground;
        else if (isUnlocked)
            backgroundImage.sprite = unlockedBackground;
        else
            backgroundImage.sprite = lockedBackground;

        if (LevelBtn) LevelBtn.interactable = isUnlocked;
    }

    public void Select() { isSelected = true; UpdateLevelState(); }
    public void Deselect() { isSelected = false; UpdateLevelState(); }
}
