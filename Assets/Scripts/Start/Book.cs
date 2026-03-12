using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Book : MonoBehaviour
{
    public TMP_Text BookName;
    public TMP_Text Progress;
    public string Name;
    public float InProgress;
    void Start()
    {
        UpdateText();
    }
    public void UpdateText()
    {
        BookName.text = Name;
        if(InProgress<100)
        {
            Progress.text = "进度：" + InProgress + "(未完成)";
        }
        else
        {
            Progress.text = "进度：" + InProgress + "(已完成)";
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
