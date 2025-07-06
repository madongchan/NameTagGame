using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LJH_CutSceneText : MonoBehaviour
{
    public int CharPerSeconds; // CPS
    private string targetMsg;
    private Text msgText;

    private int index;
    private float interval;

    //public GameObject EndCursor;        

    public LJH_voiceManager voiceManager;
    public AudioSource Audio;
    public AudioClip playerSound;
    public AudioClip bossSound;
    void Awake()
    {
        msgText = GetComponent<Text>();
    }


    public void SetMsg(string msg)
    {
        targetMsg = msg;
        EffectStart();
    }

    void EffectStart()
    {
        //EndCursor.SetActive(false);

        msgText.text = "";
        index = 0;

        interval = 1.0f / CharPerSeconds;        

        Invoke("Effecting", interval);
    }
    void Effecting()
    {
        if (msgText.text == targetMsg)
        {
            EffectEnd();
            return;
        }

        if (voiceManager.isPlayer == true)
        {
            Audio.clip = playerSound;
            Audio.Play();
        }
        else
        {
            Audio.clip = bossSound;
            Audio.Play();
        }


        msgText.text += targetMsg[index];
        index++;

        Invoke("Effecting", interval); // recursion
    }
    void EffectEnd()
    {
        //EndCursor.SetActive(true);
    }

    public void EffectSkip()
    {
        msgText.text = targetMsg;
    }
}
