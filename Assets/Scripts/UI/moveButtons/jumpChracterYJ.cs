using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class jumpChracterYJ : MonoBehaviour
{
    //GameObject object = GameObject.Find("Player");
    public Transform Player;
    public float jump;
    bool jumpBtn = false;

    public Rigidbody2D rigid;
    //Vector3 movement;

    private void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        rigid.velocity = Vector2.zero;
    }
    private void Update()
    {
        //¡°«¡≈∞
        if (jumpBtn || Input.GetKeyDown(KeyCode.Space))
        {
            //GetComponent<Rigidbody2D>().velocity = new Vector2(GetComponent<Rigidbody2D>().velocity.x, jump);
            //rigid.AddForce(Vector2.up * jump * 3, ForceMode2D.Impulse);
            rigid.velocity = new Vector2(rigid.velocity.x, jump);
            Debug.Log("jump");
            jumpBtn = false;
        }
    }

    public void JumpDown()
    {
        jumpBtn = true;
        Debug.Log("btn Click");
    }
}
