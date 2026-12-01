using System.Collections;
using UnityEngine;

// Freezes the game for a few hundredths of a second on a strong hit.
public class HitStop : MonoBehaviour
{
    static HitStop instance;
    bool frozen;

    public static void Freeze(float seconds = 0.05f)
    {
        if (!JuiceSwitch.On) return;
        if (instance == null)
            instance = new GameObject("HitStop").AddComponent<HitStop>();
        if (instance.frozen || Time.timeScale == 0f) return;   // already frozen or paused
        instance.StartCoroutine(instance.FreezeRoutine(seconds));
    }

    // PauseManager calls this: the pause owns timeScale from now on,
    // so the freeze must not set it back to 1 under the pause panel.
    public static void Cancel()
    {
        if (instance == null || !instance.frozen) return;
        instance.StopAllCoroutines();
        instance.frozen = false;
    }

    IEnumerator FreezeRoutine(float seconds)
    {
        frozen = true;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(seconds);   // real time ignores timeScale
        Time.timeScale = 1f;
        frozen = false;
    }

    // The object dies with the scene. If that happens mid-freeze,
    // never leave the next scene frozen.
    void OnDisable()
    {
        if (frozen) Time.timeScale = 1f;
        frozen = false;
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }
}
