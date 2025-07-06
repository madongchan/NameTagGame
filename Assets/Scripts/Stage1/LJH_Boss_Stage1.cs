using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LJH_Boss_Stage1 : MonoBehaviour
{
    // ��Ȱ��ȭ �� Invoke Coroutine ����
    void OnDisable()
    {
        CancelInvoke();
        StopAllCoroutines();
    }
    public LJH_Boss_WordSpawner spawner;
    public LJH_BossBoxAnim BoxAnim;

    public Transform player;
    Vector2 bossTransform;

    public float speed;

    [HideInInspector]
    public int randAttack = 0;

    [HideInInspector]
    public bool isFollow = true;
    [HideInInspector]
    public bool isWordAttack = false;
    bool isAttack2 = false;
    bool isStop = false;
    public bool isDeath = false;

    public Animator BossAnim;
    public Slider HpSlider;
    public GameObject SliderFillArea;

    private Rigidbody2D rigid;
    private BoxCollider2D BoxCol;

    public AudioSource Audio;
    public AudioClip bossFound;
    public AudioClip bossExp;
    public AudioClip biteSound;

    bool isOneTime = false;
    bool isOneTime1 = false;

    public GameObject boom1;
    public GameObject boom2;
    public GameObject boom3;
    
    public Animator a_boom1;
    public Animator a_boom2;
    public Animator a_boom3;

    //public bool isGoalWBoss = false; //?���� Ŭ���� �ߴ°� :������
    public GoalOfAllYJ isGoal;

    void Awake()
    {
        Invoke("bossFoundSound", 1.85f);

        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        BoxCol = GetComponent<BoxCollider2D>();
        rigid = GetComponent<Rigidbody2D>();

        bossTransform.y = transform.position.y;

        Invoke("AttackStart", 3.5f);

        BossAnim = GetComponent<Animator>();
    }

    void bossFoundSound()
    {
        Audio.clip = bossFound;
        Audio.Play();
    }

    void Update()
    {
        if (!isDeath)
        {
            FollowPlayerX();

            randAttack = Random.Range(0, 2); // 0 or 1 ���� �߻�
            // randAttack = 1;

            if (isAttack2 && !isStop)
            {
                transform.position = Vector2.Lerp(new Vector2(transform.position.x, transform.position.y),
                                             new Vector2(transform.position.x, transform.position.y - 15.0f), Time.deltaTime * 5.0f);
            }
            else if (!isAttack2 && new Vector2(transform.position.x, transform.position.y) != bossTransform)
            {

                transform.position = Vector2.Lerp(new Vector2(transform.position.x, transform.position.y),
                                             new Vector2(transform.position.x, bossTransform.y), Time.deltaTime * 2.5f);
            }
        }
 

        if (HpSlider.value <= 0)
        {
            

            SliderFillArea.SetActive(false);
            isDeath = true;
            BossAnim.SetTrigger("Death");
            //rigid.gravityScale = 1.0f;
            //BoxCol.isTrigger = false;

            if (isOneTime1==false)
            {
                CancelInvoke();
                StopAllCoroutines();

                // Boom Anim Start
                BoxAnim.Anim.SetBool("isUpDown", false);
                boom1.SetActive(true);
                a_boom1.SetTrigger("isBoom");
                Invoke("f_boom2", 0.5f);
                // Debug.Log("1?");
                isOneTime1 = true;
            }

            if (isOneTime == false)
            {
                Audio.clip = bossExp;
                Audio.Play();
                isOneTime = true;
            }
        }            
        else
            SliderFillArea.SetActive(true);
    }

    void f_boom2()    
    {
        // Debug.Log("2?");
        boom1.SetActive(false);
        boom2.SetActive(true);
        a_boom2.SetTrigger("isBoom");
        Audio.Play();
        Invoke("f_boom3", 0.5f);
    }
    void f_boom3()
    {
        boom2.SetActive(false);
        boom3.SetActive(true);
        a_boom3.SetTrigger("isBoom");
        Audio.Play();
        Invoke("f_boom4", 0.5f);
        
    }

    void f_boom4()
    {
        boom3.SetActive(false);

        boom1.SetActive(true);
        a_boom1.SetTrigger("isBoom");
        Audio.Play();
        Invoke("boomClear", 0.5f);

    }


    void boomClear()
    {
        CancelInvoke();
        StopAllCoroutines();

        //boom1.SetActive(false);
        //boom2.SetActive(false);
        //boom3.SetActive(false);

        //������: �ƾ� �Ѿ�°� ���� ������ �������� �ɷ� ������.
        isGoal.isGoal = true;
        isGoal.isBossGoal = true;
        isGoal.isWaBoss = true;
        GameManager.instance.isWaterBossGoal = true;
        GameManager.instance.isWaterGoal = true;
        PlayerPrefs.SetInt("isWaterBossGoal", System.Convert.ToInt16(GameManager.instance.isWaterBossGoal));
    }


    void FollowPlayerX()
    {
        if (isFollow)
        {
            transform.position = Vector2.MoveTowards(new Vector2(transform.position.x, transform.position.y),
                                                     new Vector2(player.position.x, transform.position.y), Time.deltaTime * speed);
        }
    }
    IEnumerator Attack()
    {
        while (true && !isDeath)
        {
            if (randAttack == 0)
            {
                Invoke("Attack1", 2.0f); //  ���� ���
                BoxAnim.Anim.SetBool("isUpDown", true);
                BossAnim.SetTrigger("isWordReady");

                yield return new WaitForSeconds(12.0f);
            }                
            else if (randAttack == 1)
            {
                Invoke("Attack2", 3f); // ����
                BossAnim.SetTrigger("isCrunchReady");
                yield return new WaitForSeconds(8.0f);
            }                

            
        }
    }
    void AttackStart()
    {
        StartCoroutine("Attack");
    }

    void Attack1()
    {
        BossAnim.SetBool("isWord", true);
        BoxAnim.Anim.SetBool("isUpDown", false);
        Invoke("UpDownMove", 0.5f);
        isFollow = false;
        
        //Debug.Log("���� ���!");
        Invoke("Attack1ToFollow", 1.5f);
    }

    void Attack2()
    {     
        isFollow = false;
        bossTransform = transform.position;
        isAttack2 = true;
        //Debug.Log("����!");
        //Invoke("Attack2Delay", 1.0f);
        Invoke("Attack2Delay",1.0f);

    }
     // ���� �� 255 255 255 255, ������ 200 0 0 255

 
    //���� �� ����� ������
    void Attack2Delay()
    {
        isStop = true;
        
        Invoke("Attack2ToFollow", 1.0f);
               
    }

    // ���� �� �̵� ����Ǯ��
    void Attack1ToFollow()
    {
        //isFollow = true;
        isWordAttack = false;
        spawner.isOneTime = true;
    }

    // ���� �� �̵� ����Ǯ��
    void Attack2ToFollow()
    {
        Invoke("ReturnMotionBite", 1.0f);
        isAttack2 = false;
        isFollow = true;
        isStop = false;
       
    }

    void ReturnMotionBite()
    {
        BossAnim.SetBool("isCrunch", false);
    }

    void UpDownMove()
    {
        isWordAttack = true;
        BoxAnim.Anim.SetBool("isUpDown", true);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if ((collision.gameObject.CompareTag("LeftGround") || collision.gameObject.CompareTag("RightGround")) && isAttack2)
        {             
            isStop = true;
            Audio.clip = biteSound;
            Audio.Play();
            BossAnim.SetBool("isCrunch", true);
            //Debug.Log("��");
        }

        if (collision.gameObject.CompareTag("FireBall"))
        {
            BossAnim.SetTrigger("Damage");
            HpSlider.value -= 0.21f;
            bossTransform.y -= 0.60f;
        }
            
    }   
}
