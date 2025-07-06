using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_pageFlip : MonoBehaviour
{
    public GameObject text;
    public AudioSource Audio;
    public AudioClip pageFlip;

    private Animator anim;


    void Start()
    {
        anim = GetComponent<Animator>();
        Invoke("sound", 1.5f);
        
    }

    void sound()
    {
        
        text.SetActive(false);
        anim.SetTrigger("true");
        Audio.clip = pageFlip;
        Audio.Play();
        Invoke("f_false", 0.8f);
        
    }

    void f_false()
    {
        gameObject.SetActive(false);
    }


}
