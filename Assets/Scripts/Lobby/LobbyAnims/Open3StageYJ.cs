using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Open3StageYJ : MonoBehaviour
{
    public AudioSource Audio;
    public AudioClip openSound;

    public Animator anim;
    public Button Stage3B;
    public GameObject colorP;

    private bool isopen = false;

    private void Start()
    {
        anim.SetBool("isClick", false);
    }
    private void Update()
    {
        if (GameManager.instance.isWindBossGoal)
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
        Invoke("ColorOpen", 1.2f);

    }
    public void ColorOpen()
    {
        colorP.SetActive(true);
        anim.SetBool("isClick", false);
    }
}
