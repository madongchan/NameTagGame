using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NJH_MosMove : MonoBehaviour
{
    public Transform startPos;
    public Transform endPos;
    public Transform dirPos;
    public Transform[] waypoint;
    public bool[] waypoint_pass;
    Rigidbody2D rigid;
    BoxCollider2D boxcol;
    bool isLive = true;
    public SpriteRenderer mos;
    public float leftSpeed;
    public float rightSpeed;
    Animator anim;
    public AudioSource Audio;
    public AudioClip death;
    public coatingItemYJ Coating;
    public bool isStop = false;
    private bool collisionCoating;

    public GameObject heartItem;
    public tapeItemYJ tapeItem;
    public bool isTapeItem;
    void Start()
    {
        anim = GetComponent<Animator>();
        rigid = GetComponent<Rigidbody2D>();
        boxcol = GetComponent<BoxCollider2D>();
        mos = GetComponent<SpriteRenderer>();
        transform.position = startPos.position;
        endPos.position = dirPos.position;
    }
    void FixedUpdate()
    {
        if (isLive == true)
        {
            if (mos.flipX == false) //*모기 방향이 왼쪽
            {
                if (waypoint_pass[0] == false)
                {
                    transform.position = Vector3.MoveTowards(transform.position, waypoint[0].position, Time.deltaTime * leftSpeed);
                    if (Vector3.Distance(transform.position, waypoint[0].position) < 0.1f)
                    {
                        waypoint_pass[0] = true;
                    }
                }
                if (waypoint_pass[0] == true && waypoint_pass[1] == false)
                {
                    transform.position = Vector3.MoveTowards(transform.position, waypoint[1].position, Time.deltaTime * leftSpeed);
                    if (Vector3.Distance(transform.position, waypoint[1].position) < 0.1f)
                    {
                        waypoint_pass[1] = true;
                    }
                }
                if (waypoint_pass[0] == true && waypoint_pass[1] == true && waypoint_pass[2] == false)
                {
                    transform.position = Vector3.MoveTowards(transform.position, waypoint[2].position, Time.deltaTime * leftSpeed);
                    if (Vector3.Distance(transform.position, waypoint[2].position) < 0.1f)
                    {
                        waypoint_pass[2] = true;
                    }
                }
                if (waypoint_pass[0] == true && waypoint_pass[1] == true && waypoint_pass[2] == true && waypoint_pass[3] == false)
                {
                    transform.position = Vector3.MoveTowards(transform.position, waypoint[3].position, Time.deltaTime * leftSpeed);
                    if (Vector3.Distance(transform.position, waypoint[3].position) < 0.1f)
                    {
                        waypoint_pass[3] = true;
                    }
                }
                if (waypoint_pass[0] == true && waypoint_pass[1] == true && waypoint_pass[2] == true && waypoint_pass[3] == true)
                {
                    transform.position = Vector3.MoveTowards(transform.position, dirPos.position, Time.deltaTime * leftSpeed);
                }
            }
            else //*모기 방향이 오른쪽
            {
                if (waypoint_pass[3] == false)
                {
                    transform.position = Vector3.MoveTowards(transform.position, waypoint[3].position, Time.deltaTime * leftSpeed);
                    if (Vector3.Distance(transform.position, waypoint[3].position) < 0.1f)
                    {
                        waypoint_pass[3] = true;
                    }
                }
                if (waypoint_pass[3] == true && waypoint_pass[2] == false)
                {
                    transform.position = Vector3.MoveTowards(transform.position, waypoint[2].position, Time.deltaTime * leftSpeed);
                    if (Vector3.Distance(transform.position, waypoint[2].position) < 0.1f)
                    {
                        waypoint_pass[2] = true;
                    }
                }
                if (waypoint_pass[3] == true && waypoint_pass[2] == true && waypoint_pass[1] == false)
                {
                    transform.position = Vector3.MoveTowards(transform.position, waypoint[1].position, Time.deltaTime * leftSpeed);
                    if (Vector3.Distance(transform.position, waypoint[1].position) < 0.1f)
                    {
                        waypoint_pass[1] = true;
                    }
                }
                if (waypoint_pass[3] == true && waypoint_pass[2] == true && waypoint_pass[1] == true && waypoint_pass[0] == false)
                {
                    transform.position = Vector3.MoveTowards(transform.position, waypoint[0].position, Time.deltaTime * leftSpeed);
                    if (Vector3.Distance(transform.position, waypoint[0].position) < 0.1f)
                    {
                        waypoint_pass[0] = true;
                    }
                }
                if (waypoint_pass[3] == true && waypoint_pass[2] == true && waypoint_pass[1] == true && waypoint_pass[0] == true)
                {
                    transform.position = Vector3.MoveTowards(transform.position, dirPos.position, Time.deltaTime * leftSpeed);
                }
            }
        }
    }
    private void Update()
    {
        if (Coating.isCoated == true)
        {
            boxcol.isTrigger = true;
            this.gameObject.layer = 0;
        }
        else if (Coating.isCoated == false)
        {
            boxcol.isTrigger = false;
            this.gameObject.layer = 10;
        }
        if (tapeItem.isTaped == true)
        {
            isTapeItem = true;
            boxcol.isTrigger = true;
            this.gameObject.layer = 0;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isLive == true)
        {
            if (collision.gameObject.CompareTag("startPos"))
            {
                dirPos = endPos;
                mos.flipX = false;
                for (int i = 0; i < waypoint_pass.Length; i++)
                {
                    waypoint_pass[i] = false;
                }
            }
            else if (collision.gameObject.CompareTag("endPos"))
            {
                //*transform.position = Vector2.MoveTowards(transform.position, dirPos.position, Time.deltaTime * leftSpeed);
                //*rigid.AddForce(Vector2.right * rightSpeed, ForceMode2D.Impulse);
                dirPos = startPos;
                mos.flipX = true;
                for (int i = 0; i < waypoint_pass.Length; i++)
                {
                    waypoint_pass[i] = false;
                }
            }
        }

        if (collision.gameObject.CompareTag("FireBall") && !isStop)
        {
            deatMos();
        }
        if (collision.gameObject.CompareTag("Player") && Coating.isCoated == true && !isStop)
        {
            deatMos();
        }
        if (collision.gameObject.CompareTag("Player") && isTapeItem == true && !isStop)
        {
            GameManager.instance.killEnemyCount++;

            Audio.Play();

            anim.SetTrigger("death");
            rigid.velocity = Vector3.zero;
            isLive = false;
            isStop = true;
            boxcol.enabled = false;
            rigid.gravityScale = 1;
            rigid.velocity = new Vector3(0, 3.5f, 0);
            isTapeItem = false;
            tapeItem.isTaped = false;

            this.gameObject.layer = 0;
            dropHeartItem();

            Destroy(gameObject, 2.0f);
        }
    }
    void deatMos()
    {
        GameManager.instance.killEnemyCount++;

        Audio.Play();

        anim.SetTrigger("death");
        rigid.velocity = Vector3.zero;
        isLive = false;
        isStop = true;
        boxcol.enabled = false;
        rigid.gravityScale = 1;
        rigid.velocity = new Vector3(0, 3.5f, 0);

        this.gameObject.layer = 0;
        dropHeartItem();

        Destroy(gameObject, 2.0f);
    }
    void dropHeartItem()
    {
        int random = Random.Range(0, 7);
        Debug.Log(random);

        if (random == 2)
        {
            Instantiate(heartItem, this.gameObject.transform.position, this.gameObject.transform.rotation);
            heartItem.SetActive(true);
        }
    }
}
