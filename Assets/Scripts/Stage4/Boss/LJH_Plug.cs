using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_Plug : MonoBehaviour
{
    // 비활성화 시 Invoke Coroutine 정지
    void OnDisable()
    {
        CancelInvoke();
        //StopAllCoroutines();
    }

    private bool bAttack;
    private bool bStop;
    private bool bMoveUp;
    private bool bAttackTimeDelay;
    private BoxCollider2D col;
    private Animator Anim;

    public AudioSource Audio;
    public AudioClip platform;
    void Start()
    {        
        col = GetComponent<BoxCollider2D>();
        Anim = GetComponent<Animator>();
        bAttack = false;
        Invoke("attack", 0.25f);
    }
        
    void Update()
    {        
        if(!bAttackTimeDelay)
        {
            if (!bAttack && !bStop)
                transform.Translate(new Vector2(0.0f, -2.0f * Time.deltaTime));
            if (bAttack && !bStop)
                transform.Translate(new Vector2(0.0f, -5.0f * Time.deltaTime));

            if (bStop && bMoveUp)
            {
                transform.Translate(new Vector2(0.0f, 40.0f * Time.deltaTime));
            }
        }
    }

    void attack()
    {
        bAttack = true;
        //col.isTrigger = false;
    }

    void MoveUp() 
    {
        col.enabled = false;
        bMoveUp = true;
        Anim.SetTrigger("MoveUp");
        Destroy(gameObject, 2.0f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("LeftGround") || collision.gameObject.CompareTag("RightGround"))
        {
            bAttackTimeDelay = true;
            Invoke("attackTimeDelay", 1.0f);
        }
    }

    void attackTimeDelay()
    {
        this.gameObject.tag = "Plug";
        // col.offset = new Vector2(0, -6);
        bAttackTimeDelay = false;
        Audio.clip = platform;
        Audio.Play();

        bStop = true;
        Anim.SetTrigger("attack");
        Invoke("MoveUp", 0.5f);
    }

}
