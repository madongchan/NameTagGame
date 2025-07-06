using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class stage3DoorYJ : MonoBehaviour
{
    public GameObject thisB;

    public AudioSource Audio;
    public AudioClip closeSound;

    public void Update()
    {
        if (GameManager.instance.isWindBossGoal)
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
