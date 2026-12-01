using UnityEngine;
using UnityEngine.Audio;

public static class VolumeSettings
{
    public static float GetDefault(string param)
    {
        if (param == "MusicVol") return 0.35f;
        if (param == "SFXVol") return 0.8f;
        return 1f;
    }

    public static float Load(string param)
    {
        if (SaveManager.Instance != null)
        {
            if (param == "MusicVol") return SaveManager.Instance.Data.musicVolume;
            if (param == "SFXVol") return SaveManager.Instance.Data.sfxVolume;
        }
        return PlayerPrefs.GetFloat(param, GetDefault(param));
    }

    public static void Save(string param, float value)
    {
        if (SaveManager.Instance != null)
        {
            if (param == "MusicVol") { SaveManager.Instance.SetMusicVolume(value); return; }
            if (param == "SFXVol") { SaveManager.Instance.SetSfxVolume(value); return; }
        }
        PlayerPrefs.SetFloat(param, value);
    }

    public static void Apply(AudioMixer mixer, string param, float value)
    {
        mixer.SetFloat(param, Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f);
    }
}