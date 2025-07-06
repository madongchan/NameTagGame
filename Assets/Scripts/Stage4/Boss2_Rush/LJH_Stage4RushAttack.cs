using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_Stage4RushAttack : MonoBehaviour
{
    private void OnDisable()
    {
        CancelInvoke();
    }

    [SerializeField] float speed = 1000f;

    private Rigidbody2D rb;
    private SpriteRenderer sprRen;

    public LJH_Stage4Boss2Manager Manager;

    float randomX, randomY;
    int startRandom;

    public GameObject[] wall = new GameObject[3];

    private TrailRenderer trailRen;

    [HideInInspector]
    public bool endToRand;

    public AudioSource Audio;
    public AudioClip snakeHit;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprRen = GetComponent<SpriteRenderer>();
        trailRen = GetComponent<TrailRenderer>();
        
        attackStart();
    }

    public void attackStart()
    {
        CancelInvoke();
        trailRen.Clear();

        rb.velocity = Vector2.zero;
        startRandom = Random.Range(0, 2);
        speed = Random.Range(3000f, 4000f);

        if (startRandom == 0)
        {
            sprRen.flipX = false;
            transform.position = new Vector3(20f, 13f, 0f);
            randomX = Random.Range(-1, -0.5f);
            randomY = Random.Range(-1, -0.5f);
        }
        else if (startRandom == 1)
        {
            sprRen.flipX = true;
            transform.position = new Vector3(-20f, 13f, 0f);
            randomX = Random.Range(0.5f, 1);
            randomY = Random.Range(-1,-0.5f);           
        }


        Vector2 dir = new Vector2(randomX, randomY).normalized;
        
        rb.AddForce(dir * speed);

        Invoke("trailActive", 0.3f);
        Invoke("wallActive", 0.5f);
        Invoke("endToRandFunc", 5.0f);
        //Invoke("addForceDelay", 3.5f);
    }

    void trailActive()
    {
        trailRen.enabled = true;
    }

    void wallActive()
    {        
        wall[0].SetActive(true);
        wall[1].SetActive(true);
        wall[2].SetActive(true);
    }

    void endToRandFunc()
    {        
        wall[0].SetActive(false);
        wall[1].SetActive(false);
        wall[2].SetActive(false);
        Invoke("endDelay", 1.0f);        
    }

    void endDelay()
    {
        endToRand = true;
        rb.velocity = Vector2.zero;
        Manager.initBool();
        trailRen.enabled = false;

    }

    //void addForceDelay()
    //{
    //    rb.velocity = Vector2.zero;

    //    randomX = Random.Range(-1f, 1f);
    //    randomY = Random.Range(-1f, 1f);

    //    Vector2 dir = new Vector2(randomX, randomY).normalized;

    //    rb.AddForce(dir * speed);

    //    Invoke("addForceDelay", 3.5f); // recursion
    //}

    void OnCollisionEnter2D(Collision2D collision)
    {
        Audio.clip = snakeHit;
        Audio.Play();

        if (collision.gameObject.CompareTag("Player"))
        {
            rb.velocity *= 1.2f; // 플레이어 닿으면 힘빠지는거 보정
            // 걍 공격 성공 시 지워버릴까?
        }
        else
        {
            rb.velocity *= 0.9f; // 운동력 감소
        }

        if (collision.gameObject.CompareTag("leftWall"))
        {
            sprRen.flipX = true;            
        }

        if (collision.gameObject.CompareTag("rightWall"))
        {
            sprRen.flipX = false;            
        }

        //if (collision.gameObject.CompareTag("upWall"))
        //{
        //    rb.velocity = Vector2.zero;

        //    randomX = Random.Range(-0.8f, 0.8f);
        //    randomY = Random.Range(-0.8f, 0.8f);

        //    Vector2 dir = new Vector2(randomX, randomY).normalized;

        //    rb.AddForce(dir * speed);
        //}

    }
}
