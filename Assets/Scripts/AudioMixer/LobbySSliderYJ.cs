using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;


public class LobbySSliderYJ : MonoBehaviour
{

    [SerializeField] AudioMixer mixer;
    [SerializeField] Slider bgmSlider;
    [SerializeField] Slider sfxSlider;

    const string MIXER_BGM = "BGM";
    const string MIXER_SFX = "SFx";

    private void Awake()
    {
        bgmSlider.onValueChanged.AddListener(SetMusicVolum);
        sfxSlider.onValueChanged.AddListener(SetSFxVolum);
    }
    void SetMusicVolum(float value)
    {
        mixer.SetFloat(MIXER_BGM, Mathf.Log10(value) * 20);
        GameManager.instance.bgmSound = value;
    }
    void SetSFxVolum(float value)
    {
        mixer.SetFloat(MIXER_SFX, Mathf.Log10(value) * 20);
        GameManager.instance.sfxSound = value;
    }
}
