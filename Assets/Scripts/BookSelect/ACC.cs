using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ACC : MonoBehaviour
{
    public float Accuracy;
    public TMP_Text AccuracyText;
    void Start()
    {
        UpdateText();
    }
    public void UpdateText()
    {
        AccuracyText.text = Accuracy+"%";
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
