using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LJH_Stage4Boss : MonoBehaviour
{
    // 비활성화 시 Invoke Coroutine 정지
    void OnDisable()
    {
        CancelInvoke();
        StopAllCoroutines();
    }
    // stage4 보스, 추격전

    public Transform player;
    public LJH_BossWordSpawner spawner;
    public LJH_HypnoAtkColor HypnoColor;
    public LJH_BossHP bossHP;

    public float speed;

    [HideInInspector]
    public bool isFollow = true;
    [HideInInspector]
    public bool isWordAttack = false;

    [HideInInspector]
    public bool phase2 = false;
    [HideInInspector]
    public bool phase3 = false;

    private bool phase2OneTime = false;
    private bool phase2Trans = false;
    
    private bool phase3OneTime = false;
    private bool phase3Trans = false;

    private bool phase2AttackOneTime = false;
    private bool phase3AttackOneTime = false;

    [HideInInspector]
    public bool bHpInit = false;

    private Animator anim;

    [HideInInspector]
    public float HypnoRand;

    public GameObject HypnoAttackArea;

    public AudioSource Audio;
    public AudioClip HypnoSound;
    public AudioClip bossFound;

    public GameObject camTarget;
    public Camera mainCam;

    public Slider phase1Slider;
    public Slider phase2Slider;
    public Slider phase3Slider;

    public GameObject phase1Handle;
    public GameObject phase2Handle;
    public GameObject phase3Handle;

    bool isStart = false;
    bool distanceSlider1 = false;
    //bool distanceSlider2 = false;

    public GameObject gotobos2Stage;
    Vector3 v_player;

    void Awake()
    {
       
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        anim = GetComponent<Animator>();

        Invoke("bossFoundSound", 1.85f);
        
    }

    void bossFoundSound()
    {
        Audio.clip = bossFound;
        Audio.Play();

        isStart = true;

        StartCoroutine("Attack");
    }

    public bool CheckObjIsInCam(GameObject target)
    {
        Vector3 screenPoint = mainCam.WorldToViewportPoint(target.transform.position);
        bool onScreen = screenPoint.z > 0 && screenPoint.x > 0 && screenPoint.x < 1 && screenPoint.y > 0 && screenPoint.y < 1;

        return onScreen;
    }

    void hypnoDelay()
    {
        StartCoroutine("HypnoAtk");
    }

    void Update()
    {
        // Debug.Log(CheckObjIsInCam(camTarget));

        // 플레이어 추격
        if (isFollow && !bHpInit && isStart)
        {
            if (phase3)
            {
                // 카메라 하단에 숨겨질 경우에 자동 삭제
                Vector3 view = Camera.main.WorldToScreenPoint(transform.position);

                transform.position = Vector2.MoveTowards(new Vector2(transform.position.x, transform.position.y),
                                                        new Vector2(transform.position.x, player.position.y - 27.5f), Time.deltaTime * (speed + 10));
            }
            else
            {
                transform.Translate(new Vector2(0.0f, speed * Time.deltaTime));
            }
            
        }

        // hp 회복
        if (bHpInit)
        {
            if (bossHP.HPSlider.value < 1)
            {
                bossHP.HPSlider.value += 0.33f * Time.deltaTime;
            }

            // 회복을 마치면
            if (bossHP.HPSlider.value == 1)
            {
                bHpInit = false;
                isFollow = true;

                // 페이즈별로 공격 제한
                if (!phase2AttackOneTime && phase2)
                {                    
                    StartCoroutine("Attack");
                    distanceSlider1 = true;
                    phase2AttackOneTime = true;
                }

                if (!phase3AttackOneTime && !phase2 && phase3)
                {
                    Invoke("hypnoDelay", 5.0f);
                    //distanceSlider2 = true;
                    phase3AttackOneTime = true;
                }

            }

        }


        if (!phase2 && bossHP.HPSlider.value <= 0 && !phase2Trans)
        {
            StopAllCoroutines();
            CancelInvoke();

            Invoke("phaseHP", 0.75f);
            Invoke("pause1phaseBoss", 1.0f);
                        
            phase2Trans = true;
           
        }
        else if (!phase2 && bossHP.HPSlider.value > 0)
        {
            phase1Slider.value = 1 - bossHP.HPSlider.value;
            
            phase1Handle.SetActive(true);
        }

        if (phase2 && !phase3 && bossHP.HPSlider.value <= 0 && !phase3Trans)
        {
            StopAllCoroutines();
            CancelInvoke();

            Invoke("phaseHP", 0.75f);
            Invoke("pause2phaseBoss", 1.0f);
    
            phase3Trans = true;
        }
        else if (phase2 && !phase3 && bossHP.HPSlider.value > 0 && distanceSlider1)
        {
            phase2Slider.value = 1 - bossHP.HPSlider.value;
        }

        if (phase2)
        {
            phase2Handle.SetActive(true);
            phase1Slider.value = 1;
            phase1Handle.SetActive(false);
        }

        //2페이즈
        if (phase2 && !phase2OneTime)
        {            
            isFollow = false;        
            phase2OneTime = true;
        }

        //3페이즈
        if (phase3 && !phase3OneTime)
        {
            v_player = new Vector3(player.position.x,player.position.y,player.position.z);
            isFollow = false;           
            phase3OneTime = true;
        }

        if (phase3)
        {
            phase1Slider.value = 1;
            phase2Slider.value = 1;
            phase1Handle.SetActive(false);
            phase2Handle.SetActive(false);
            phase3Handle.SetActive(true);
            phase3Slider.value = // 1 - ((포탈-플레이어값(업데이트) / (포탈-플레이어값(고정))
              1- ((gotobos2Stage.transform.position.y - player.position.y)
              / (gotobos2Stage.transform.position.y - v_player.y));
        }

    }

    void phaseHP()
    {
        bHpInit = true;
    }
        

    void pause1phaseBoss()
    {
        
        phase2 = true;
    }

    void pause2phaseBoss()
    {
        phase2 = false;
        phase3 = true;
    }

    IEnumerator Attack() // 글자 뱉기 공격
    {
        while (true && !phase3 && !bHpInit)
        {           
            Invoke("Attack1", 2.0f); 
            yield return new WaitForSeconds(8.0f);
        }
    }

    void Attack1()
    {
        //spit ready anim
        anim.SetTrigger("SpitReady");

        Invoke("UpDownMove", 2.0f);
        

        //Debug.Log("글자 뱉기!");
        
    }

    // 공격 중 이동 제한풀기
    public void Attack1ToFollow()
    {        
        if (phase2)
        {
            speed = 5.5f;
        }
        //speed = 11.0f;

        //isFollow = true;
        isWordAttack = false;
        spawner.isOneTime = true;

        //return to idle anim
        anim.SetTrigger("Idle");

    }

    void UpDownMove()
    {
        //spit anim
        anim.SetTrigger("Spit");
        isFollow = false;
        isWordAttack = true;
        // Invoke("Attack1ToFollow", 1.0f);
    }

    IEnumerator HypnoAtk()
    {
        while (true && phase3)
        {
            anim.SetTrigger("HypnoReady");
            Invoke("Attack2", 2.0f);
            //랜덤 숫자 배정하기
            HypnoRand = Random.Range(0, 3); // 0 ~ 2
            colorTrigger();

            yield return new WaitForSeconds(15.0f);
        }
    }

    void Attack2()
    {
        Audio.clip = HypnoSound;
        Audio.Play();
        speed = 8.0f;

        anim.SetTrigger("Hypno");
        //anim.SetTrigger("Idle");
        //랜덤 넣기
        if (HypnoRand == 0)
        {
            HypnoColor.anim.SetTrigger("Blue");
        }            
        if (HypnoRand == 1)
        {
            HypnoColor.anim.SetTrigger("Green");
        }            
        if (HypnoRand == 2)
        {
            HypnoColor.anim.SetTrigger("Red");            
        }            

        isFollow = true;
        HypnoAttackArea.SetActive(true);
        Invoke("Attack2ToFollow",8.0f);
    }

    void colorTrigger()
    {
        if (HypnoRand == 0)
        {            
            HypnoColor.anim.SetTrigger("BlueReady");
        }
        else if (HypnoRand == 1)
        {
            HypnoColor.anim.SetTrigger("GreenReady");            
        }
        else if (HypnoRand == 2)
        {
            HypnoColor.anim.SetTrigger("RedReady");
        }
    }

    void Attack2ToFollow()
    {
        isFollow = true;
        //speed = 13.0f;
        speed = 9f;

        HypnoAttackArea.SetActive(false);
        anim.SetTrigger("Idle");
        HypnoColor.anim.SetTrigger("Init");

    }

}
