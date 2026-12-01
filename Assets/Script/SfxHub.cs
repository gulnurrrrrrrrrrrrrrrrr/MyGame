using UnityEngine;

public class SfxHub : MonoBehaviour
{
    public static SfxHub Instance;

    public AudioSource sfxSource;   
    public AudioSource uiSource;    
    public AudioClip clickClip, loseClip, deathClip;

    void Awake()
    {
        
        if (Instance != null && Instance != this) return;
        Instance = this;
    }

    public static void Play(AudioClip clip, float volume = 1f, bool varyPitch = true)
    {
        if (Instance == null || clip == null) return;
        Instance.sfxSource.pitch = varyPitch ? Random.Range(0.92f, 1.08f) : 1f;
        Instance.sfxSource.PlayOneShot(clip, volume);
    }

    public static void Click()
    {
        if (Instance == null || Instance.clickClip == null) return;
        Instance.uiSource.pitch = 1f;
        Instance.uiSource.PlayOneShot(Instance.clickClip);
    }

    public static void Lose()
    {
        if (Instance != null) Play(Instance.loseClip, 1f, false);
    }

    public static void Death()
    {
        if (Instance != null) Play(Instance.deathClip, 1f, false);
    }
}