using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LJH_CurtainFadeOut : MonoBehaviour
{
    
    public Animator anim;
    
    void Start()
    {
        // bFadeOut = false;
        anim = GetComponent<Animator>();
    }
}
