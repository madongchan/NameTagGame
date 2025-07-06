using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LJH_Boss_Word : MonoBehaviour
{
    // ��Ȱ��ȭ �� Invoke Coroutine ����
    void OnDisable()
    {
        CancelInvoke();
        //StopAllCoroutines();
    }
    // ���ڰ� �÷������� �����̴� �ӵ�
    public int speed = 5;
    
    // ���� ���� ��
    bool Down = true;
    bool Left = false;
    bool Right = false;

    // ���� ������ ����
    bool goingLeft = false;
    bool goingRight = false;

    Rigidbody2D rigid;
    BoxCollider2D col;

    // ���?��
    float UpPower;
    // ���?����
    float RandAngle;

    public GameObject ground;

    void Awake()
    {
        // Stage1, 4 ����
        if (SceneManager.GetActiveScene().name != "bos_Stage4")
            Destroy(gameObject, 10.0f);
        else
            Destroy(gameObject, 30.0f);

        b_Down();

        goingLeft = false;
        goingRight = false;

        rigid = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();
        UpPower = 25.0f;
    }

    void Start()
    {
        if (SceneManager.GetActiveScene().name == "bos_Stage4")
        {
            // phase 1
            if (!GameObject.Find("bos_Stage4_Silther").GetComponent<LJH_Stage4Boss>().phase2)
            {
                rigid.velocity = new Vector3(0, UpPower, 0);
                col.enabled = false;
                Invoke("DownVector", 6.0f);
            }
            // phase 2
            if (GameObject.Find("bos_Stage4_Silther").GetComponent<LJH_Stage4Boss>().phase2)
            {
                RandAngle = Random.Range(-5, 6);
                rigid.velocity = new Vector3(RandAngle, UpPower, 0);
                col.enabled = false;
                Invoke("DownVector", 6.0f);
            }
        }
            
    }

    // ���� �������� �ӵ�
    void DownVector()
    {
        rigid.velocity = new Vector3(0, -UpPower - 10.0f, 0);
        // col.isTrigger = false;
        col.enabled = true;
    }

    void Update()
    {
        if (Down && !Left && !Right)
        {
            transform.Translate(0, -speed * Time.deltaTime, 0);
            goingLeft = false;
            goingRight = false;
        }            
        else if (Left && !Down && !Right)
        {
            transform.Translate(-speed * Time.deltaTime, 0, 0);
            goingLeft = true;
            goingRight = false;
        }
        else if (Right && !Left && !Down)
        {
            transform.Translate(speed * Time.deltaTime, 0, 0);
            goingRight = true;
            goingLeft = false;
        }           

    }

    void colTrue()
    {
        col.enabled = true;
    }


    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine("DelayDestroy");
            //Destroy(gameObject);
        }

        if (collision.gameObject.CompareTag("LeftGround") && !goingLeft)
        {
            rigid.velocity = Vector2.zero;

            b_Right();
        }
        if (collision.gameObject.CompareTag("RightGround") && !goingRight)
        {
            rigid.velocity = Vector2.zero;

            b_Left();
        }
        if (collision.gameObject.CompareTag("stage4Ground"))
        {
            ground = collision.gameObject;
        }
    }

    IEnumerator DelayDestroy()
    {
        yield return new WaitForSeconds(0.05f);
        Destroy(gameObject);
    }
    // �̵��ϴٰ� �÷����� �������?�Ʒ��� �������Բ� ���ľ���

    //void OnTriggerStay2D(Collider2D collision)
    //{
    //    if (collision.gameObject == ground)
    //    {
    //        col.enabled = false;
    //        Invoke("colTrue", 0.5f);

    //        Left = false;
    //        Down = true;
    //        Right = false;
    //    }
    //}


    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("LeftGround") && goingLeft)
        {
            col.enabled = false;
            Invoke("colTrue", 0.75f);

            b_Down();
        }
        if (collision.gameObject.CompareTag("LeftGround") && goingRight)
        {
            b_Right();
        }
        if (collision.gameObject.CompareTag("RightGround") && goingRight)
        {
            col.enabled = false;
            Invoke("colTrue", 0.75f);

            b_Down();
        }
        if (collision.gameObject.CompareTag("RightGround") && goingLeft)
        {
            b_Left();
        }

        if (collision.gameObject.CompareTag("stage4Ground"))
        {
            col.enabled = false;
            Invoke("colTrue", 0.75f);

            b_Down();
        }

    }

    void b_Right()
    {
        Right = true;
        Down = false;
        Left = false;
    }
    void b_Left()
    {
        Left = true;
        Down = false;
        Right = false;
    }
    void b_Down()
    {
        Left = false;
        Down = true;
        Right = false;
    }
}
