using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Open4StageYJ : MonoBehaviour
{
    public AudioSource Audio;
    public AudioClip openSound;

    public Animator anim;
    public Button Stage4B;
    public GameObject scissorP;

    private bool isopen = false;


    private void Start()
    {
        anim.SetBool("isClick", false);
    }
    private void Update()
    {
        if (GameManager.instance.isColorBossGoal)
        {
            isopen = true;
        }
        else
        {
            isopen = false;
        }
    }
    public void isClick()
    {
        if (isopen)
        {
            buttonPush();
            Debug.Log("ø≠∏≤");
        }
        else
        {
            Debug.Log("¿·±Ë");
        }
    }
    public void buttonPush()
    {
        anim.SetBool("isClick", true);
        Audio.clip = openSound;
        Audio.Play();
        Invoke("ScissorOpen", 1.2f);

    }
    public void ScissorOpen()
    {
        scissorP.SetActive(true);
        anim.SetBool("isClick", false);
    }
}
