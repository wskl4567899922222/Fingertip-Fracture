using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class FightGameUIAutoBuilder
{
    [MenuItem("MyEditor/AutoCreate_FightPanelUI")]
    public static void AutoCreateFightPanelUI()
    {
        Scene scene = SceneManager.GetActiveScene();
        bool changed = false;

        Canvas canvas = Object.FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            changed = true;
        }

        EnsureEventSystem(ref changed);

        FightPanel fightPanel = Object.FindObjectOfType<FightPanel>();
        if (fightPanel == null)
        {
            GameObject panelGo = CreateUIObject("FightPanel", canvas.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1920, 1080));
            fightPanel = panelGo.AddComponent<FightPanel>();
            changed = true;
        }

        Undo.RecordObject(fightPanel, "Auto Create FightPanel UI");

        GameObject pausePanel = EnsurePanel("PausePanel", fightPanel.transform, ref changed);
        pausePanel.SetActive(false);

        Button pauseBtn = EnsureButton("PauseBtn", fightPanel.transform, "||", new Vector2(60, -60), ref changed);

        TMP_Text currentWordText = EnsureTMPText("CurrentWordText", fightPanel.transform, "", 48, new Vector2(0, 180), new Vector2(600, 100), TextAlignmentOptions.Center, ref changed);
        TMP_Text inputText = EnsureTMPText("InputText", fightPanel.transform, "", 42, new Vector2(0, 120), new Vector2(600, 80), TextAlignmentOptions.Center, ref changed);

        GameObject comboGroup = EnsureContainer("Combo", fightPanel.transform, new Vector2(780, -420), new Vector2(220, 120), ref changed);
        TMP_Text comboText = EnsureTMPText("ComboCountText", comboGroup.transform, "X0", 42, Vector2.zero, new Vector2(220, 100), TextAlignmentOptions.Center, ref changed);

        Slider hpBar = EnsureSlider("Progress", fightPanel.transform, new Vector2(-680, -420), new Vector2(360, 26), ref changed);
        TMP_Text hpText = EnsureTMPText("HPText", fightPanel.transform, "100/100", 28, new Vector2(-680, -455), new Vector2(220, 50), TextAlignmentOptions.Center, ref changed);

        TMP_Text waveText = EnsureTMPText("WaveText", fightPanel.transform, "WAVE 1", 34, new Vector2(0, 470), new Vector2(300, 60), TextAlignmentOptions.Center, ref changed);
        TMP_Text levelNameText = EnsureTMPText("LevelNameText", fightPanel.transform, "Level", 30, new Vector2(-770, 500), new Vector2(420, 60), TextAlignmentOptions.Left, ref changed);

      
      

        fightPanel.PausePanel = pausePanel;
        fightPanel.PauseButton = pauseBtn;
       
        fightPanel.CurrentWordText = currentWordText;
        fightPanel.InputText = inputText;
        fightPanel.ComboText = comboText;
        fightPanel.ComboGroup = comboGroup;
        fightPanel.HPBar = hpBar;
        fightPanel.HPText = hpText;
        fightPanel.WaveText = waveText;
        fightPanel.LevelNameText = levelNameText;

        EditorUtility.SetDirty(fightPanel);
     

        if (changed)
        {
            EditorSceneManager.MarkSceneDirty(scene);
        }

        Selection.activeGameObject = fightPanel.gameObject;
        Debug.Log("[FightGameUIAutoBuilder] FightPanel 所需物体已自动生成并绑定完成。");
    }

    private static void EnsureEventSystem(ref bool changed)
    {
        if (Object.FindObjectOfType<EventSystem>() != null) return;

        GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        Undo.RegisterCreatedObjectUndo(es, "Create EventSystem");
        changed = true;
    }

  

    private static GameObject EnsurePanel(string name, Transform parent, ref bool changed)
    {
        Transform child = parent.Find(name);
        if (child == null)
        {
            GameObject go = CreateUIObject(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1920, 1080));
            Image bg = EnsureComponent<Image>(go, ref changed);
            bg.color = new Color(0f, 0f, 0f, 0.6f);
            changed = true;
            return go;
        }

        return child.gameObject;
    }

    private static GameObject EnsureContainer(string name, Transform parent, Vector2 anchoredPos, Vector2 size, ref bool changed)
    {
        Transform child = parent.Find(name);
        if (child != null) return child.gameObject;

        GameObject go = CreateUIObject(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), anchoredPos, size);
        changed = true;
        return go;
    }

    private static Button EnsureButton(string name, Transform parent, string label, Vector2 anchoredPos, ref bool changed)
    {
        Transform child = parent.Find(name);
        GameObject go;
        if (child == null)
        {
            go = CreateUIObject(name, parent, new Vector2(0f, 1f), new Vector2(0f, 1f), anchoredPos, new Vector2(120, 60));
            Image image = EnsureComponent<Image>(go, ref changed);
            image.color = new Color(1f, 1f, 1f, 0.9f);
            changed = true;
        }
        else
        {
            go = child.gameObject;
        }

        Button button = EnsureComponent<Button>(go, ref changed);
        EnsureTMPText("Label", go.transform, label, 30, Vector2.zero, new Vector2(120, 60), TextAlignmentOptions.Center, ref changed);
        return button;
    }

    private static Button EnsureCenterButton(string name, Transform parent, string label, Vector2 anchoredPos, Vector2 size, ref bool changed)
    {
        Transform child = parent.Find(name);
        GameObject go;
        if (child == null)
        {
            go = CreateUIObject(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), anchoredPos, size);
            Image image = EnsureComponent<Image>(go, ref changed);
            image.color = new Color(1f, 1f, 1f, 0.95f);
            changed = true;
        }
        else
        {
            go = child.gameObject;
        }

        Button button = EnsureComponent<Button>(go, ref changed);
        EnsureTMPText("Label", go.transform, label, 30, Vector2.zero, size, TextAlignmentOptions.Center, ref changed);
        return button;
    }

    private static Image EnsureImage(string name, Transform parent, Vector2 anchoredPos, Vector2 size, ref bool changed)
    {
        Transform child = parent.Find(name);
        GameObject go;
        if (child == null)
        {
            go = CreateUIObject(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), anchoredPos, size);
            changed = true;
        }
        else
        {
            go = child.gameObject;
        }

        Image image = EnsureComponent<Image>(go, ref changed);
        image.color = Color.white;
        return image;
    }

    private static Slider EnsureSlider(string name, Transform parent, Vector2 anchoredPos, Vector2 size, ref bool changed)
    {
        Transform child = parent.Find(name);
        GameObject go;
        if (child == null)
        {
            go = CreateUIObject(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), anchoredPos, size);
            Image bg = EnsureComponent<Image>(go, ref changed);
            bg.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);
            changed = true;
        }
        else
        {
            go = child.gameObject;
        }

        Slider slider = EnsureComponent<Slider>(go, ref changed);
        slider.minValue = 0f;
        slider.maxValue = 100f;
        slider.value = 100f;
        return slider;
    }

    private static TMP_Text EnsureTMPText(string name, Transform parent, string content, float fontSize, Vector2 anchoredPos, Vector2 size, TextAlignmentOptions alignment, ref bool changed)
    {
        Transform child = parent.Find(name);
        GameObject go;
        if (child == null)
        {
            go = CreateUIObject(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), anchoredPos, size);
            changed = true;
        }
        else
        {
            go = child.gameObject;
        }

        TextMeshProUGUI tmp = EnsureComponent<TextMeshProUGUI>(go, ref changed);
        tmp.text = content;
        tmp.fontSize = fontSize;
        tmp.alignment = alignment;
        tmp.color = Color.white;
        return tmp;
    }

    private static T EnsureComponent<T>(GameObject go, ref bool changed) where T : Component
    {
        T comp = go.GetComponent<T>();
        if (comp == null)
        {
            comp = go.AddComponent<T>();
            changed = true;
        }

        return comp;
    }

    private static GameObject CreateUIObject(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(go, "Create " + name);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        return go;
    }
}
