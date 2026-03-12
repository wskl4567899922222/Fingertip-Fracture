using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StartPanel : MonoBehaviour
{
    public StartGame StartGame;
    public LevelContext LevelContext;
    public Book Book;

    void Start()
    {
        RefreshBookName();
    }

    private void OnEnable()
    {
        RefreshBookName();
    }

    public void RefreshBookName()
    {
        string bookId = PlayerPrefsUtil.GetString(GameConsts.KEY_SELECTED_BOOK, "CET-4");
        Book.Name = bookId;
        Book.UpdateText();
    }

    void Update()
    {
    }
}