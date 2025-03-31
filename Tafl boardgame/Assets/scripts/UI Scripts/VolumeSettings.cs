using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Serialization;
using UnityEngine.UI;
public class VolumeSettings : MonoBehaviour
{

    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider soundSlider;

    private void Start()
    {
        if (PlayerPrefs.HasKey("MainVolume"))
        {
            LoadVolume();
        }
        else
        {
            SetVolume();
        }
        
    }

    public void SetVolume()
    {
        float volume = soundSlider.value;
        mixer.SetFloat("Volume", Mathf.Log10(volume)*20);
        PlayerPrefs.SetFloat("MainVolume", volume);
    }

    private void LoadVolume()
    {
        soundSlider.value = PlayerPrefs.GetFloat("MainVolume");
        SetVolume();
    }
}
