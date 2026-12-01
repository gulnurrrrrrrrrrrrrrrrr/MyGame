using UnityEngine;

// Visual only: a background layer that follows the camera on X at a fraction of its speed.
// factor 1 = stuck to the camera (sky), 0 = part of the world. Runs after CameraFollow and CameraShake.
[DefaultExecutionOrder(2000)]
public class ParallaxLayer : MonoBehaviour
{
    [Range(0f, 1f)] public float factor = 0.5f;
    public float baseX;   // X of the layer when the camera is at X = 0

    void LateUpdate() { Follow(Camera.main); }

    public void Follow(Camera cam)
    {
        if (cam == null) return;
        Vector3 p = transform.position;
        p.x = baseX + cam.transform.position.x * factor;
        transform.position = p;
    }
}
