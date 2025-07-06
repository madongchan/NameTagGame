using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_Trash : MonoBehaviour
{
    private Rigidbody2D rigid;
    private CircleCollider2D col;
    public float UpPower;

    public GameObject BroomStick;
    public tapeItemYJ followTape;
    public GameObject tapeItem;

    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        col = GetComponent<CircleCollider2D>();
        UpPower = Random.Range(5.0f, 12.0f);
        Destroy(gameObject, 5.0f);
    }

    void Start()
    {
        this.gameObject.layer = 10;
        Destroy(gameObject, 20.0f);
        rigid.velocity = new Vector3(-UpPower, UpPower, 0);
    }

    void Update()
    {
        BroomStick = GameObject.FindWithTag("BroomStick");

        followTape = GameObject.Find("Tape").GetComponent<tapeItemYJ>();
        tapeItem = GameObject.Find("Tape");
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("BroomStick"))
        {            
            if (BroomStick) // Null Check
            {
                transform.parent = BroomStick.transform;
            }            
            rigid.gravityScale = 0;
            col.isTrigger = true;
            Destroy(gameObject, 0.5f);
        }

        // 테이프 아이템을 먹은 상태인 경우_유진
        if (collision.gameObject.CompareTag("Player")&& (followTape.isTaped == true))
        {
            Debug.Log("테이프 충돌 무시 진행 쓰레기");

            col.isTrigger = true;
            this.gameObject.layer = 0;

            Destroy(gameObject, 0.3f); // 2초 뒤에 오브젝트를 파괴한다.
            //Destroy(tapeItem, 0.5f);
            followTape.isTaped = false;
        }
    }
}
