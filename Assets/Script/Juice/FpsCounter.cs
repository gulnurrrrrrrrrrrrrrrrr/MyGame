using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// On-screen FPS counter + "FX ON/OFF" button for the before/after video.
// Created once when the game starts and kept between scenes.
public class FpsCounter : MonoBehaviour
{
    TMP_Text label;
    TMP_Text switchLabel;
    float timer;
    int frames;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        Application.targetFrameRate = 60;   // phones default to 30
        var go = new GameObject("FpsCounter");
        DontDestroyOnLoad(go);
        go.AddComponent<FpsCounter>().BuildUI();
        SceneManager.sceneLoaded += (s, m) => { if (s.name == "Win") WinCelebration(); };
        if (SceneManager.GetActiveScene().name == "Win") WinCelebration();
    }

    static void WinCelebration()
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        Vector3 c = cam.transform.position;
        JuiceFx.Win(c + new Vector3(-3f, -2f, 0f));
        JuiceFx.Win(c + new Vector3(3f, -2f, 0f));
    }

    void BuildUI()
    {
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;
        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        gameObject.AddComponent<GraphicRaycaster>();

        // top centre: free in landscape (hearts left, pause right, controls at the bottom)
        label = MakeText("FPS", new Vector2(-90f, -12f), 34);

        var btnGo = new GameObject("FxSwitch", typeof(RectTransform), typeof(Image), typeof(Button));
        btnGo.transform.SetParent(transform, false);
        var rt = (RectTransform)btnGo.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(90f, -10f);
        rt.sizeDelta = new Vector2(150f, 48f);
        btnGo.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.45f);
        btnGo.GetComponent<Button>().onClick.AddListener(() =>
        {
            JuiceSwitch.Toggle();
            RefreshSwitch();
        });
        switchLabel = MakeText("FX ON", Vector2.zero, 30, btnGo.transform);
        var srt = switchLabel.rectTransform;
        srt.anchorMin = Vector2.zero; srt.anchorMax = Vector2.one; srt.pivot = new Vector2(0.5f, 0.5f);
        srt.anchoredPosition = Vector2.zero; srt.sizeDelta = Vector2.zero;
        RefreshSwitch();
    }

    TMP_Text MakeText(string text, Vector2 pos, float size, Transform parent = null)
    {
        var go = new GameObject("Text", typeof(RectTransform));
        go.transform.SetParent(parent != null ? parent : transform, false);
        var t = go.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.alignment = TextAlignmentOptions.Center;
        t.color = Color.white;
        t.raycastTarget = false;
        var rt = t.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(160f, 50f);
        return t;
    }

    void RefreshSwitch()
    {
        switchLabel.text = JuiceSwitch.On ? "FX ON" : "FX OFF";
        switchLabel.color = JuiceSwitch.On ? new Color(1f, 0.6f, 0.2f) : Color.gray;
    }

    void Update()
    {
        frames++;
        timer += Time.unscaledDeltaTime;   // real time: correct during hit stop and pause
        if (timer < 0.5f) return;          // new text twice a second
        int fps = Mathf.RoundToInt(frames / timer);
        label.text = fps + " FPS";
        label.color = fps >= 30 ? new Color(0.4f, 1f, 0.5f) : new Color(1f, 0.4f, 0.4f);
        frames = 0;
        timer = 0f;
    }
}
