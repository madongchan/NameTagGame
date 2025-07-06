using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;


public class soundManagerYJ : MonoBehaviour
{
    [SerializeField] AudioMixer mixer;
    [SerializeField] Slider bgmSlider;
    [SerializeField] Slider sfxSlider;

    const string MIXER_BGM = "BGM";
    const string MIXER_SFX = "SFx";

    void Start()
    {
        bgmSlider.value = (float)GameManager.instance.bgmSound;
        sfxSlider.value = (float)GameManager.instance.sfxSound;        

        mixer.SetFloat(MIXER_BGM, Mathf.Log10((float)GameManager.instance.bgmSound)*20);
        mixer.SetFloat(MIXER_SFX, Mathf.Log10((float)GameManager.instance.sfxSound) * 20);
    }

}
