using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    public AudioMixer mixer;
    public AudioSource a, b;   
    AudioSource current;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }   
        Instance = this;
        current = a;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (Instance != this) return;
        
        VolumeSettings.Apply(mixer, "MasterVol", VolumeSettings.Load("MasterVol"));
        VolumeSettings.Apply(mixer, "MusicVol", VolumeSettings.Load("MusicVol"));
        VolumeSettings.Apply(mixer, "SFXVol", VolumeSettings.Load("SFXVol"));
    }

    void OnApplicationPause(bool paused)
    {
        if (paused) PlayerPrefs.Save();  
    }

    public void Play(AudioClip clip, float fade = 1f)
    {
        if (clip == null) return;
        if (current.clip == clip && current.isPlaying) return;   
        AudioSource next = current == a ? b : a;
        next.clip = clip;
        next.volume = 0f;
        next.Play();
        StopAllCoroutines();
        StartCoroutine(Crossfade(current, next, fade));
        current = next;
    }

    IEnumerator Crossfade(AudioSource from, AudioSource to, float time)
    {
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / time)
        {
            from.volume = 1f - t;
            to.volume = t;
            yield return null;
        }
        from.Stop();
        to.volume = 1f;
    }
}