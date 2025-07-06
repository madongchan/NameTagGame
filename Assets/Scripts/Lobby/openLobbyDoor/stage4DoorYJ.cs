using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class stage4DoorYJ : MonoBehaviour
{
    public GameObject thisB;

    public AudioSource Audio;
    public AudioClip closeSound;

    public void Update()
    {
        if (GameManager.instance.isColorBossGoal)
        {
            thisB.SetActive(false);
        }
    }

    public void Unlock()
    {
        Audio.clip = closeSound;
        Audio.Play();
    }
}
