using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_Stage4_Boss2 : MonoBehaviour
{

    // 비활성화 시 Invoke Coroutine 정지
    void OnDisable()
    {
        CancelInvoke();
        StopAllCoroutines();
    }

    // stage4 전투, 내려찍기
    [Space(10f)]
    public LJH_tail tail;
    public LJH_Stage4Boss2WaterGunHit waterGunHit;
    public LJH_Stage4Boss2Manager Manager;
    public LJH_tailHitArea tailhitarea;
    public SpriteRenderer tailSprRen;

    [Space(10f)]
    private Animator Anim;
    public Animator TailAnim;

    private float tailAttackTime;

    [HideInInspector]
    public float bossWaterGunHitCount;

    [HideInInspector]
    public bool oneTimeActive;
    [HideInInspector]
    public bool endToRand;

    [Space(10f)]
    public GameObject boss2Group;

    bool animEnd;

    [HideInInspector]
    public bool isFollow; // tail follow
    [HideInInspector]
    public bool isTailInit; // tail follow

    public AudioSource Audio;
    public AudioClip snakeHit;


    // tailSlideAttack
    bool isOneTime;
    public int tailBorderCount;
    public bool tailMoveRight;
    public bool tailMoveLeft;
    public GameObject leftBorder;
    public GameObject righttBorder;
        

    void Start()
    {
        isFollow = false;
        Anim = GetComponent<Animator>();
        Invoke("StartCor", 2.0f);
    }

    void Update()
    {
        if (tailhitarea.HpSlider.value <= 0)
        {
            isFollow = false;
            tail.transform.position = new Vector3(tail.transform.position.x, tail.transform.position.y, 2.5f);
        }
        // 아래에서 위로 올라오기
        if (!animEnd && boss2Group.transform.position.y < 3)
        {
            boss2Group.transform.Translate(0, 12.0f*Time.deltaTime, 0);
        }

        // 물총에 지칠 때 초기화 후 다시 공격
        if (waterGunHit.isTiredWaterGun && !oneTimeActive && boss2Group.transform.position.y >= 0)
        {
            CancelInvoke();
            StopAllCoroutines();
            Invoke("startAttack", 1.0f);
            oneTimeActive = true;
        }

        // 위에서 아래로 내려가기
        if (animEnd && boss2Group.transform.position.y > -15.0f)
        {
            boss2Group.transform.Translate(0, -10.0f * Time.deltaTime, 0);
        }

        // 공격 모션 끝나면 random으로 다른 공격 모션 전해주기 --> Boss Manager
        if (animEnd && boss2Group.transform.position.y <= -15.0f)
        {
            animEnd = false;
            endToRand = true;
        }

        if (tailMoveLeft && !tailMoveRight && tailBorderCount < 2 && tailhitarea.HpSlider.value > 0)
        {
            tail.transform.Translate(new Vector3(-12.5f * Time.deltaTime,0, 0));
        }
        else if(!tailMoveLeft && tailMoveRight && tailBorderCount < 2 && tailhitarea.HpSlider.value > 0)
        {
            tail.transform.Translate(new Vector3(12.5f * Time.deltaTime, 0, 0));
        }        
        
        if (!isOneTime && tailBorderCount >= 2)
        {
            // 다 쓸어가고나서 off시키기
            Invoke("tailColliderSwitchOff", 0.1f);

            // 이부분에 쓸어가기 만들고 인보크 시간 조정하면댐
            Invoke("tailAttackCount", 1.55f);

            isOneTime = true;
        }

    }

    /*
     * 공격 모션 흐름
     */

    public void startAttack()
    {
        waterGunHit.isTiredWaterGun = false;
        CancelInvoke();
        StopAllCoroutines();

        endToRand = false;

        Invoke("StartCor", 2.0f);
    }

    void StartCor()
    {
        isFollow = true;
        isTailInit = false;
        Invoke("Noticed", 2.0f);
    }

    void Noticed()
    {
        // Debug.Log("Noticed");
        isFollow = false;
        Anim.SetTrigger("noticed");
        TailAnim.SetTrigger("noticed");
        Invoke("AttackMotion",2.0f);
    }

    void AttackMotion()
    {
        Anim.SetTrigger("attack");
        TailAnim.SetTrigger("attack");
        Invoke("tailColliderSwitchOn", 0.45f);

        //Invoke("TiredMotion", 6.0f);
    }

    void tailColliderSwitchOn()
    {
        tail.tailAttackAreaCollider.enabled = true;

        Audio.clip = snakeHit;
        Audio.Play();

        tail.tailCollider.enabled = true;
        // z 값 이용해서 우선순위
        tail.transform.position = new Vector3(tail.transform.position.x, tail.transform.position.y, -1.0f);
        

        //Anim.SetTrigger("searching");
        //TailAnim.SetTrigger("idle");


        // 쓸기
        if (tail.transform.position.x - leftBorder.transform.position.x >= 
            righttBorder.transform.position.x - tail.transform.position.x)
        {
            tailMoveLeft = true;
            tailMoveRight = false;
        }
        else if(tail.transform.position.x - leftBorder.transform.position.x <
            righttBorder.transform.position.x - tail.transform.position.x)
        {
            tailMoveLeft = false;
            tailMoveRight = true;
        }
        
                
        Invoke("tailcoliderslide", 0.1f);

        // 이부분에 쓸어가기 만들고 인보크 시간 조정하면댐
        //Invoke("tailAttackCount", 1.55f);

        tailAttackTime++;
    }

    void tailcoliderslide()
    {
        tail.tailAttackAreaCollider.enabled = true;
        tail.tailCollider.enabled = false;
        tail.tailHitAreaCollider.enabled = true;
    }
    
    void tailColliderSwitchOff()
    {        
        tail.tailAttackAreaCollider.enabled = false;
        tail.tailCollider.enabled = false;
        tail.tailHitAreaCollider.enabled = true;
    }

    void tailAttackCount()
    {
        isOneTime = false;
        tailBorderCount = 0;

        tail.transform.position = new Vector3(tail.transform.position.x, tail.transform.position.y, 2.5f);

        if (tailAttackTime < 3 && !tail.isHit)
        {
            isFollow = true;
            tailMoveLeft = false;
            tailMoveRight = false;

            TailAnim.SetTrigger("idle");
            Anim.SetTrigger("searching");

            tail.tailHitAreaCollider.enabled = false;
            // Invoke("tailColliderSwitchOn", 1.0f);
            Invoke("Noticed", 3.0f);

        }
        else if (tailAttackTime >= 3 && !tail.isHit)
        {            
            TiredMotion();
        }
        else if (tail.isHit)
        {
            //Debug.Log("Dd");
            TailAnim.SetTrigger("idle");
            InitMotion();            
        }
    }

    void TiredMotion()
    {
        isFollow = false;
        isTailInit = true;
        Anim.SetTrigger("tired");
        TailAnim.SetTrigger("idle");
        tail.tailCollider.enabled = false;
        tail.tailHitAreaCollider.enabled = false;
        Invoke("InitTiredMotion", 2.0f);
    }
    public void InitTiredMotion()
    {
        isTailInit = true;
        tail.tailCollider.enabled = false;
        tail.tailHitAreaCollider.enabled = false;
        tail.tailAttackAreaCollider.enabled = false;
        tailAttackTime = 0;
        tail.isHit = false;
        isOneTime = false;
        tailBorderCount = 0;
        tailMoveLeft = false;
        tailMoveRight = false;

        Anim.SetTrigger("searching");

        // 공격 끝
        //        
        Manager.initBool();
        animEnd = true;
    }
    public void InitMotion()
    {
        isTailInit = true;
        tail.tailCollider.enabled = false;
        tail.tailHitAreaCollider.enabled = false;
        tail.tailAttackAreaCollider.enabled = false;
        tailAttackTime = 0;
        tail.isHit = false;
        isOneTime = false;
        tailBorderCount = 0;
        tailMoveLeft = false;
        tailMoveRight = false;
        
        Anim.SetTrigger("searching");
        TailAnim.SetTrigger("idle");

        // 공격 끝
        //        
        Manager.initBool();
        animEnd = true;
    }
    public void InitMotionWater()
    {
        CancelInvoke();

        tail.tailCollider.enabled = false;
        tail.tailHitAreaCollider.enabled = false;
        tail.tailAttackAreaCollider.enabled = false;
        tailBorderCount = 0;
        tailMoveLeft = false;
        tailMoveRight = false;
    }
}
