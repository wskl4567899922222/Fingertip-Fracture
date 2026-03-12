using TMPro;
using UnityEngine;

public class ChapterGroup : MonoBehaviour
{
    public TMP_Text ChapterTitle;
    public Transform LevelsRow;

    public void Bind(int chapter)
    {
         ChapterTitle.text = $"CHAPTER {chapter:00}";
    }
}
