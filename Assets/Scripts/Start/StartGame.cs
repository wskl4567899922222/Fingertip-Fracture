using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    public TMP_InputField StartGameText;

    [Header("要跳转的场景")]
    public string targetScene = "BookSelect";

    void Start()
    {
        if (StartGameText != null)
            StartGameText.onValueChanged.AddListener(OnInputChanged);
    }

    void OnDestroy()
    {
        if (StartGameText != null)
            StartGameText.onValueChanged.RemoveListener(OnInputChanged);
    }

    void OnInputChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return;

        value = value.Trim();

        // 忽略大小写
        if (string.Equals(value, "start", System.StringComparison.OrdinalIgnoreCase))
        {
            SceneManager.LoadSceneAsync(targetScene);
        }
    }
}
