using System.Collections;
using UnityEngine;

// White flash on hit. Needs the HitFlash Shader Graph material
// (property _FlashAmount) on the SpriteRenderer.
// Without that material it falls back to a red tint, like before.
public class HitFlash : MonoBehaviour
{
    [SerializeField] float flashTime = 0.08f;
    [SerializeField] Color fallbackTint = Color.red;

    static readonly int FlashId = Shader.PropertyToID("_FlashAmount");

    SpriteRenderer sr;
    MaterialPropertyBlock block;   // one value per renderer, the shared material stays shared
    bool hasShader;
    Coroutine routine;

    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        block = new MaterialPropertyBlock();
        hasShader = sr != null && sr.sharedMaterial != null && sr.sharedMaterial.HasProperty(FlashId);
    }

    public void Flash()
    {
        if (sr == null) return;
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        if (!hasShader || !JuiceSwitch.On)
        {
            Color old = Color.white;
            sr.color = fallbackTint;
            yield return new WaitForSeconds(0.1f);
            sr.color = old;
            yield break;
        }

        Set(1f);                                      // pure white
        yield return new WaitForSeconds(flashTime);   // scaled: holds longer during hit stop
        for (float t = 0f; t < 0.05f; t += Time.deltaTime)
        {
            Set(1f - t / 0.05f);                      // fade back in 0.05 s
            yield return null;
        }
        Set(0f);
        routine = null;
    }

    void Set(float v)
    {
        sr.GetPropertyBlock(block);   // keep what the SpriteRenderer already put there
        block.SetFloat(FlashId, v);
        sr.SetPropertyBlock(block);
    }

    void OnDisable()
    {
        if (sr != null && hasShader) Set(0f);
    }
}
