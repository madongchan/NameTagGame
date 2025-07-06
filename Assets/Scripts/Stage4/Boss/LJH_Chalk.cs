using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_Chalk : MonoBehaviour
{
    public float rand;
    public GameObject boss;

    private SpriteRenderer sprRen;
    private bool isAttackBoss;
    
    void Awake()
    {
        sprRen = GetComponent<SpriteRenderer>();
        boss = GameObject.FindWithTag("Boss");
        Destroy(gameObject, 5.0f);
    }

    void Start()
    {
        if (transform.position.x < 0)
        {
            rand = 0;
            sprRen.flipX = false;
        }

        if (transform.position.x >= 0)
        {
            rand = 1;
            sprRen.flipX = true;
        }
    }

    void Update()
    {
        // º¸½º¿¡°Ô °ø°Ý °¡´ÉÇÑÁö, ÁÂ ¿ì ·£´ý
        if (!isAttackBoss)
        {
            if (rand == 0)
            {
                transform.Translate(new Vector2(6.0f * Time.deltaTime, 0 * Time.deltaTime));
            }

            if (rand == 1)
            {
                transform.Translate(new Vector2(-6.0f * Time.deltaTime, 0 * Time.deltaTime));
            }
        }

        if (isAttackBoss)
        {
            transform.position = Vector2.Lerp(new Vector2(transform.position.x, transform.position.y),
                                             new Vector2(boss.transform.position.x, boss.transform.position.y), Time.deltaTime * 2.5f);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // ºÎÃ¤Âû½Ï °ø°Ý
        if (collision.gameObject.CompareTag("JumpAttack")
            && GameObject.Find("bos_Stage4_Silther").GetComponent<LJH_Stage4Boss>().phase2)
        {
            this.gameObject.layer = 0;
            isAttackBoss = true;
            gameObject.tag = "attackChalk";
        }
    }

}
