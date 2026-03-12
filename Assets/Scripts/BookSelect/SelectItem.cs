using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Game.Data;

public enum LevelDifficult
{
    Easy,
    Normal,
    Hard
}
public class SelectItem : MonoBehaviour
{
    public Button ClickBtn;
    public TMP_Text Name;
    public Slider Progress;
    public TMP_Text ProgressText;
    public Image Difficult;
    public Sprite Easy;
    public Sprite Normal;
    public Sprite hard;
    public Sprite NormalImg;
    public Sprite ClickImg;
    public int BookIndex { get; private set; } = -1;

    private void Awake()
    {
        BookInit();
    }

    void Start()
    {
       
        if (ClickBtn != null)
            ClickBtn.onClick.AddListener(OnBookSelected);
    }
    public void BindBookIndex(int bookIndex)
    {
        BookIndex = bookIndex;
    }
    public void BookInit()
    {
        var bookHelper = HelperMgr.Get<BookHelper>();


        string bookName = bookHelper.GetNameByIndex(BookIndex);
        string bookId = WordBookLoader.NormalizeBookId(bookName);

        // 保存选择到全局
        if (GameManager.Instance != null)
            GameManager.Instance.SelectBook(bookId);
        else
            PlayerPrefsUtil.SetString(GameConsts.KEY_SELECTED_BOOK, bookId);

        Debug.Log($"[SelectItem] 选择词书: '{bookName}' → bookId='{bookId}'");
        
        // 更新进度显示
        UpdateProgress(bookId);
    }
    /// <summary>
    /// 点击选择词书：将词书名称存入 PlayerPrefs，供 GameFlowController 读取。
    /// </summary>
    private void OnBookSelected()
    {
        BookInit();

        // 高亮当前选中项（通知父级刷新所有项的选中状态）
        var parent = transform.parent;
        if (parent != null)
        {
            foreach (var item in parent.GetComponentsInChildren<SelectItem>())
            {
                item.SetSelected(item == this);
            }
        }
        StartPanel startPanel = FindObjectOfType<StartPanel>(true);
        if (startPanel != null)
        {
            startPanel.RefreshBookName();
        }
    }

    /// <summary>
    /// 更新该词书的学习进度显示
    /// </summary>
    public void UpdateProgress(string bookId)
    {
        // 尝试临时加载词书统计进度
        var words = WordBookLoader.LoadWords(bookId);
        if (words.Count == 0) return;

        int learned = 0;
        foreach (var w in words)
        {
            string key = $"WS:{bookId}:{System.Uri.EscapeDataString(w)}";
            if (PlayerPrefs.GetInt(key, 0) > 0) learned++;
        }

        float progress = (float)learned / words.Count;
        if (Progress != null) Progress.value = progress;
        if (ProgressText != null) ProgressText.text = $"{learned}/{words.Count}";
    }
   
    public void UpdateDifficultImg(LevelDifficult levelDifficult)
    {
        if(levelDifficult==LevelDifficult.Easy)
        {
            Difficult.sprite = Easy;
        }
        else if(levelDifficult==LevelDifficult.Normal)
        {
            Difficult.sprite = Normal;
        }
        else
        {
            Difficult.sprite = hard;
        }
    }
  
    public void SetSelected(bool isSelected)
    {
        if (isSelected == true)
        {

            ClickBtn.GetComponent<Image>().sprite = ClickImg;

        }
        else
        {

            ClickBtn.GetComponent<Image>().sprite = NormalImg;
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
