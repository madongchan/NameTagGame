using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UnlockStageYJ : MonoBehaviour
{
    public AudioSource Audio;
    public AudioClip closeSound;
    public Button unlockB;
    
    public void UnlockedSound()
    {
        if (unlockB.interactable == false)
        {
            Audio.clip = closeSound;
            Audio.Play();
        }
    }
}
