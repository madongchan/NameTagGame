using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_BroomStick : MonoBehaviour
{
    bool isUp = false;
    bool isDown = false;
    Rigidbody2D rigid;

    void Start()
    {        
        rigid = GetComponent<Rigidbody2D>();
        //rigid.gravityScale = 0;
    }

    void Update()
    {
        if (!isUp && !isDown)
            transform.Translate(new Vector2(-15.0f * Time.deltaTime, 0 * Time.deltaTime));
        else if (isUp)
            transform.Translate(new Vector2(0, 30.0f * Time.deltaTime));
        else if (isDown)
            transform.Translate(new Vector2(0, -30.0f * Time.deltaTime));
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
       
    }
    void OnTriggerExit2D(Collider2D collision)
    {
   
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("endPos"))
        {
            Destroy(gameObject);
        }
        if (collision.gameObject.CompareTag("BroomCollider"))
        {
            rigid.gravityScale = 0;
            isUp = true;
        }
    }
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("BroomCollider"))
        {
            rigid.gravityScale = 50.0f;
            isUp = false;
        }
    }
}
