using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public TMP_Text Name;
    public float SpeedCoeddicient;
    void Start()
    {
        
    }

    public void InitData(string word ,float WordSpeedCoefficient)
    {
        Name.text = word;
        SpeedCoeddicient = WordSpeedCoefficient;
    }
    // Update is called once per frame
    void Update()
    {
        Vector3 targetPosition = transform.position;
        targetPosition.z -= 1 * SpeedCoeddicient * Time.deltaTime;
        transform.position = targetPosition;
    }
}
