using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// One switch for the before/after video. Every effect checks JuiceSwitch.On.
public static class JuiceSwitch
{
    public static bool On { get; private set; } = true;

    public static void Toggle()
    {
        On = !On;
        ApplyToVolumes();
    }

    // Post-processing is a scene object, so switch every Volume in the scene.
    public static void ApplyToVolumes()
    {
        foreach (Volume v in Object.FindObjectsByType<Volume>(FindObjectsSortMode.None))
            v.enabled = On;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Init()
    {
        On = true;   // fresh value when Domain Reload is off
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene s, LoadSceneMode m)
    {
        if (!On) ApplyToVolumes();   // a new scene keeps the OFF state
    }
}
