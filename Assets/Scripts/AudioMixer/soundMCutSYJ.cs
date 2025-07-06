using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class soundMCutSYJ : MonoBehaviour
{
    [SerializeField] AudioMixer mixer;
    const string MIXER_BGM = "BGM";

    private void Start()
    {
        mixer.SetFloat(MIXER_BGM, Mathf.Log10((float)GameManager.instance.bgmSound) * 20);
    }
}
