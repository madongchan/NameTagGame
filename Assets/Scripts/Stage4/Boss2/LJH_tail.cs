using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_tail : MonoBehaviour
{
    public LJH_Stage4_Boss2 Boss;

    [HideInInspector]
    public BoxCollider2D tailCollider;
    public BoxCollider2D tailHitAreaCollider;
    public BoxCollider2D tailAttackAreaCollider;
    public Animator bossAnim;

    Transform playerTransform;

    public float speed;

    public bool isHit;

    void Start()
    {
        tailCollider = GetComponent<BoxCollider2D>();
        //anim = GetComponent<Animator>();

        playerTransform = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
    }

    void Update()
    {
        if (Boss.isFollow)
        {            
            transform.position = Vector3.MoveTowards(new Vector3(transform.position.x, transform.position.y, transform.position.z),
                                                     new Vector3(playerTransform.position.x, transform.position.y, transform.position.z), Time.deltaTime * speed);
        }

        if (Boss.isTailInit)
        {
            transform.position = new Vector3(-7.41f, transform.position.y, transform.position.z);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isHit = true;
            //Debug.Log("¸Â¾Ò´Ù");           
        }

        if (collision.gameObject.CompareTag("border"))
        {
            if (Boss.tailMoveLeft && !Boss.tailMoveRight)
            {
                Boss.tailBorderCount++;
                Boss.tailMoveLeft = false;
                Boss.tailMoveRight = true;
            }
            else if(!Boss.tailMoveLeft && Boss.tailMoveRight)
            {
                Boss.tailBorderCount++;
                Boss.tailMoveLeft = true;
                Boss.tailMoveRight = false;
            }
        }
    }

}
