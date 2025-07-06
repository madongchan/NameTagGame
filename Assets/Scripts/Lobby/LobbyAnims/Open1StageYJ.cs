using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Open1StageYJ : MonoBehaviour
{
    public AudioSource Audio;
    public AudioClip openSound;

    public Animator anim;
    public Button Stage1B;
    public GameObject waterP;

    private void Start()
    {
        anim.SetBool("isClick", false);
        Stage1B.onClick.AddListener(buttonPush);
    }
    public void buttonPush()
    {
        anim.SetBool("isClick", true);
        Audio.clip = openSound;
        Audio.Play();
        Invoke("WaterOpen", 1.2f);

    }
    public void WaterOpen()
    {
        waterP.SetActive(true);
        anim.SetBool("isClick", false);
    }
}