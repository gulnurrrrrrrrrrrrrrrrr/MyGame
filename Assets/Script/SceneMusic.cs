using UnityEngine;

public class SceneMusic : MonoBehaviour
{
    public AudioClip track;

    void Start()
    {
        if (MusicManager.Instance != null) MusicManager.Instance.Play(track);
    }
}