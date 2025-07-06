using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LJH_Stage4BossSlide : MonoBehaviour
{
    // 비활성화 시 Invoke Coroutine 정지
    void OnDisable()
    {
        CancelInvoke();
        //StopAllCoroutines();
    }

    [Space(10f)]
    public LJH_Stage4Boss2Manager Manager;
    public LJH_Stage4SlideTailCollider tailCollider;

    [Space(10f)]
    public GameObject tail;
    public GameObject hitArea;

    private Animator anim;

    [Space(10f)]
    private SpriteRenderer SprRen;
    public SpriteRenderer TailSprRen;

    bool isLeft = false;
    [HideInInspector]
    public bool atkEnd = false;    

    // Update 호출 제한
    bool isOneTime = false;
    bool isOneTime2 = false;
    bool isOneTime3 = false;
    bool isOneTime4 = false;
    bool isOneTime5 = false;
    

    [HideInInspector]
    public bool endToRand;
    [Space(10f)]
    public Slider HpSlider;
    bool isDead = false;

    public AudioSource Audio;
    public AudioClip slideSound;

    public BoxCollider2D leftBossCol;
    public BoxCollider2D rightBossCol;

    public GameObject boom1;
    public GameObject boom2;
    public GameObject boom3;

    void Awake()
    {
        anim = GetComponent<Animator>();
        SprRen = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!atkEnd && !isDead)
        {            
            if (!isOneTime3)
            {
                CancelInvoke();
                StopAllCoroutines();
                endToRand = false;
                anim.SetTrigger("isSlide");
                isOneTime3 = true;                
            }

            if (Manager.slide_RandomPos == 0)
            {
                boom1.transform.position = new Vector3(-13.37f, -2.91f, -0.6f);
                boom2.transform.position = new Vector3(1.59f, -4.75f, -0.6f);
                boom3.transform.position = new Vector3(14.79f, 3.44f, -0.6f);

                leftBossCol.enabled = true;
                rightBossCol.enabled = false;

                SprRen.flipX = false;
                TailSprRen.flipX = false;
                hitArea.transform.localPosition = new Vector3(4.15f, 0.19f, 0);

                tailCollider.leftCollider.enabled = false;
                tailCollider.RightCollider.enabled = true;

                // 꼬리
                if (tail.transform.position.x > 15.33f && !isLeft)
                {
                    tail.transform.Translate(-5.0f * Time.deltaTime, 0, 0);
                }

                if (tail.transform.position.x < 20.5f && isLeft)
                {
                    tail.transform.Translate(5.0f * Time.deltaTime, 0, 0);
                }

                // 몸통
                if (gameObject.transform.position.x < -4.3f && !isLeft)
                {             
                    transform.Translate(10.0f * Time.deltaTime, 0, 0);
                    if(isOneTime4==false)
                    {
                        Audio.clip = slideSound;
                        Audio.Play();
                        Audio.loop = true;
                        isOneTime4 = true;
                    }
                }

                if (gameObject.transform.position.x >= -4.3f && !isLeft)
                {
                    if (!isOneTime)
                    {
                        Audio.Stop();
                        anim.SetTrigger("isAtk");
                        hitArea.SetActive(true);
                        Invoke("AtkEnd", 3.3f);
                        isOneTime = true;
                    }

                }

                if (gameObject.transform.position.x > -24.0f && isLeft)
                {
                    if (isOneTime5 == false)
                    {
                        Audio.clip = slideSound;
                        Audio.Play();
                        Audio.loop = true;
                        isOneTime5 = true;
                    }
                    transform.Translate(-10.0f * Time.deltaTime, 0, 0);
                }

                if (gameObject.transform.position.x <= -24.0f && isLeft)
                {

                    isLeft = false;
                    atkEnd = true;
                    if (atkEnd)
                    {
                        if (!isOneTime2)
                        {
                            anim.SetTrigger("isEnd");
                            
                            isOneTime2 = true;

                            // 공격 끝                            
                            InitBool();
                            Manager.initBool();
                            endToRand = true;                            
                        }
                    }
                }

            }
            else if (Manager.slide_RandomPos == 1)
            {
                boom1.transform.position = new Vector3(-16.5f, -0.4f, -0.6f);
                boom2.transform.position = new Vector3(-0.1f, -4.5f, -0.6f);
                boom3.transform.position = new Vector3(9.4f, -1.2f, -0.6f);

                leftBossCol.enabled = false;
                rightBossCol.enabled = true;

                SprRen.flipX = true;
                TailSprRen.flipX = true;
                hitArea.transform.localPosition = new Vector3(-4.1f, 0.19f, 0);

                tailCollider.leftCollider.enabled = true;
                tailCollider.RightCollider.enabled = false;

                // 꼬리
                if (tail.transform.position.x > -20.5f && isLeft)
                {
                    tail.transform.Translate(-5.0f * Time.deltaTime, 0, 0);
                }

                if (tail.transform.position.x < -15.33f && !isLeft)
                {
                    tail.transform.Translate(5.0f * Time.deltaTime, 0, 0);
                }

                // 몸통
                if (gameObject.transform.position.x > 4.5f && !isLeft)
                {
                    if (isOneTime4 == false)
                    {
                        Audio.clip = slideSound;
                        Audio.Play();
                        Audio.loop = true;
                        isOneTime4 = true;
                    }
                    transform.Translate(-10.0f * Time.deltaTime, 0, 0);
                }

                if (gameObject.transform.position.x <= 4.5f && !isLeft)
                {
                    if (!isOneTime)
                    {
                        Audio.Stop();
                        anim.SetTrigger("isAtk");
                        hitArea.SetActive(true);
                        Invoke("AtkEnd", 3.3f);
                        isOneTime = true;
                    }

                }

                if (gameObject.transform.position.x < 24.5f && isLeft)
                {
                    if (isOneTime5 == false)
                    {
                        Audio.clip = slideSound;
                        Audio.Play();
                        Audio.loop = true;
                        isOneTime5 = true;
                    }
                    transform.Translate(10.0f * Time.deltaTime, 0, 0);
                }

                if (gameObject.transform.position.x >= 24.5f && isLeft)
                {

                    isLeft = false;
                    atkEnd = true;
                    if (atkEnd)
                    {
                        if (!isOneTime2)
                        {
                            anim.SetTrigger("isEnd");                            
                            isOneTime2 = true;

                            // 공격 끝
                            InitBool();
                            Manager.initBool();
                            endToRand = true;                            
                        }
                    }
                }
            }

           
        }

        if(HpSlider.value <= 0)
        {
            isDead = true;
        }
       
    }

    void AtkEnd()
    {
        hitArea.SetActive(false);
        anim.SetTrigger("atkend"); // 피격시에도 켜지기 때문에 오류발생
        isLeft = true;        
    }

    void InitBool()
    {        
        isOneTime = false;
        isOneTime2 = false;
        isOneTime3 = false;
        isOneTime4 = false;
        isOneTime5 = false;
    }

}
