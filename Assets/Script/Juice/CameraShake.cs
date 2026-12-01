using UnityEngine;

// Shake for the camera. CameraFollow moves the camera in LateUpdate,
// so we remove last frame's offset in Update (before the follow)
// and add the new offset after the follow (late execution order).
[DefaultExecutionOrder(1000)]
public class CameraShake : MonoBehaviour
{
    static CameraShake instance;

    Vector3 offset;      // what we added last frame
    float timeLeft;
    float duration;
    float strength;

    // Call from anywhere: CameraShake.Shake(0.2f, 0.15f)
    public static void Shake(float time = 0.2f, float strength = 0.15f)
    {
        if (!JuiceSwitch.On) return;
        if (instance == null)
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            instance = cam.GetComponent<CameraShake>();
            if (instance == null) instance = cam.gameObject.AddComponent<CameraShake>();
        }
        // a weaker shake never cuts a stronger one short
        if (instance.timeLeft > 0f && strength < instance.strength) return;
        instance.duration = time;
        instance.timeLeft = time;
        instance.strength = strength;
    }

    void Update()
    {
        transform.position -= offset;   // give CameraFollow the clean position
        offset = Vector3.zero;
    }

    void LateUpdate()
    {
        if (timeLeft <= 0f) return;
        timeLeft -= Time.deltaTime;     // scaled: stops on pause and during hit stop
        float k = Mathf.Clamp01(timeLeft / duration);   // 1 -> 0: the shake decays
        offset = (Vector3)(Random.insideUnitCircle * strength * k * k);
        transform.position += offset;
    }

    void OnDisable()
    {
        transform.position -= offset;
        offset = Vector3.zero;
        timeLeft = 0f;
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }
}
