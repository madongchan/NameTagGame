using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JH_ToothpasteBall : MonoBehaviour
{
    // 비활성화 시 Invoke Coroutine 정지
    void OnDisable()
    {
        CancelInvoke();
        //StopAllCoroutines();
    }

    public float UpPower;
    Rigidbody2D rigid;
    Transform trans;
    SpriteRenderer sprRen;

    public float transDir;

    tapeItemYJ tapeItem;
    public bool isTapeItem;

    private BoxCollider2D boxCol;

    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        trans = GetComponent<Transform>();
        sprRen = GetComponent<SpriteRenderer>();

        boxCol = GetComponent<BoxCollider2D>();
        tapeItem = GameObject.FindWithTag("tapeItem").GetComponent<tapeItemYJ>();
    }
    void Start()
    {
        Destroy(gameObject, 3.0f);
        rigid.velocity = new Vector3(0, UpPower, 0);
        Invoke("transImg", transDir);
    }
    private void Update()
    {
        if (tapeItem.isTaped == true)
        {
            isTapeItem = true;
            boxCol.isTrigger = true;
            this.gameObject.layer = 0;
        }
    }
    void transImg()
    {
        sprRen.flipY = true;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && isTapeItem == true)
        {
            boxCol.enabled = false;
            rigid.gravityScale = 1;
            Destroy(gameObject, 2.0f);

            isTapeItem = false;
            tapeItem.isTaped = false;
        }
    }
}
