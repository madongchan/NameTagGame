using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NJH_Mosquito : MonoBehaviour
{
    public Animator anim;

    void Awake()
    {
        //anim = GetComponent<Animator>();
        //rigid = GetComponent<Rigidbody2D>();
        //boxCol = GetComponent<BoxCollider2D>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("FireBall"))
        {
            anim.SetTrigger("death");
            Destroy(gameObject, 0.5f);
        }
    }
}
