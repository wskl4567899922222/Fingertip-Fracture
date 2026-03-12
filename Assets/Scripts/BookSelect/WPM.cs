using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WPM : MonoBehaviour
{
    public TMP_Text WPMText;
    public TMP_Text DefeatText;
    public float Defeat;
    public float WPMCount;
    void Start()
    {
        UpdateText();
    }
    public void UpdateText()
    {
        WPMText.text = WPMCount.ToString();
        DefeatText.text = "»÷°ÜÁË" + Defeat + "%µÄµÐÈË";
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
