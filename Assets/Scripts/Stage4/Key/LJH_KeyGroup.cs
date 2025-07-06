using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_KeyGroup : MonoBehaviour
{
    public bool isWindSkill;

    //public Animator Anim;
    public BoxCollider2D col;

    void Update()
    {
        if (isWindSkill)
        {
            col.enabled = false;
            //Anim.enabled = false;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("FireBall"))
        {
            //Anim.SetTrigger("isRotate");
        }

    }
}
