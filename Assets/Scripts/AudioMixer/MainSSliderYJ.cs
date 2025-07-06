using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class MainSSliderYJ : MonoBehaviour
{
    [SerializeField] AudioMixer mixer;
    [SerializeField] Slider bgmSlider;
    [SerializeField] Slider sfxSlider;

    const string MIXER_BGM = "BGM";
    const string MIXER_SFX = "SFx";

    private float min = 0.0001f;

    private void Awake()
    {
        bgmSlider.onValueChanged.AddListener(SetMusicVolum);
        sfxSlider.onValueChanged.AddListener(SetSFxVolum);
    }
    private void Start()
    {
        bgmSlider.value = 1.0f;
        sfxSlider.value = 1.0f;
        mixer.SetFloat(MIXER_BGM, Mathf.Log10(1.0f) * 20);
        mixer.SetFloat(MIXER_SFX, Mathf.Log10(1.0f) * 20);

        GameManager.instance.bgmSound = 1.0f;
        GameManager.instance.sfxSound = 1.0f;
    }
    void SetMusicVolum(float value)
    {
        mixer.SetFloat(MIXER_BGM, Mathf.Log10(value) * 20);
        GameManager.instance.bgmSound = value;
        if (bgmSlider.value < min)
            bgmSlider.value = min;
    }
    void SetSFxVolum(float value)
    {
        mixer.SetFloat(MIXER_SFX, Mathf.Log10(value) * 20);
        GameManager.instance.sfxSound = value;
    }
}
