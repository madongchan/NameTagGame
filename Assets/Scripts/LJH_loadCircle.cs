using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_loadCircle : MonoBehaviour
{
    public SelectSkillsYJ skill;
    public Animator anim;
    public GameObject loadCircle;

    void Update()
    {
        if (skill.isClick)
        {
            loadCircle.SetActive(true);
            anim.SetBool("load", true);
        }
        else if(!skill.isClick)
        {
            loadCircle.SetActive(false);
            anim.SetBool("load", false);
        }
    }
}
