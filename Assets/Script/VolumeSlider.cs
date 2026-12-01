
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    public AudioMixer mixer;
    public string param = "MusicVol";   
    public Slider slider;               

    void Start()   
    {
        slider.value = VolumeSettings.Load(param);
        slider.onValueChanged.AddListener(Set);
        Set(slider.value);
    }

    void Set(float value)
    {
        VolumeSettings.Apply(mixer, param, value);
        VolumeSettings.Save(param, value);
    }

    void OnDisable()
    {
        PlayerPrefs.Save();   
    }
}