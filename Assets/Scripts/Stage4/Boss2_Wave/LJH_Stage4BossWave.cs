using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_Stage4BossWave : MonoBehaviour
{
    // 비활성화 시 Invoke Coroutine 정지
    void OnDisable()
    {
        CancelInvoke();
        StopAllCoroutines();
    }
    [Space(10f)]
    public LJH_Stage4WaveSpawner waveSpawner;
    public LJH_Stage4Boss2Manager Manager;
    public LJH_tailHitArea tailHit;
    public LJH_Stage4TailCollider tailCollider;    

    [Space (10f)]
    public GameObject bossGroup;
    public GameObject waveSpawnerPos;
        
    private Animator Anim;
    [Space (10f)]
    private SpriteRenderer SprRen;
    public SpriteRenderer TailSprRen;

    [HideInInspector]
    public bool attackTime;
    [HideInInspector]
    public bool endToRand;

    bool animEnd;
    bool oneTimeActive = false;

    public GameObject boom1;
    public GameObject boom2;
    public GameObject boom3;

    void Awake()
    {
        Anim = GetComponent<Animator>();
        SprRen = GetComponent<SpriteRenderer>();
    }
    
    void Update()
    {
        if (tailHit.HpSlider.value <= 0)
        {
            CancelInvoke();
            StopAllCoroutines();
        }
        else 
        {
            if (!animEnd && bossGroup.transform.position.y < 3.17)
            {
                bossGroup.transform.Translate(0, 10.0f * Time.deltaTime, 0);
            }
            if (!oneTimeActive && bossGroup.transform.position.y >= 3.17)
            {
                CancelInvoke();
                StopAllCoroutines();
                Invoke("Attack", 1.0f);
                oneTimeActive = true;
            }
            if (animEnd && bossGroup.transform.position.y > -17.0f)
            {
                bossGroup.transform.Translate(0, -10.0f * Time.deltaTime, 0);
            }
            if (animEnd && bossGroup.transform.position.y <= -17.0f)
            {
                animEnd = false;
                endToRand = true;
            }
        }
        
        if (Manager.wave_RandomPos == 0)
        {
            boom1.transform.localPosition = new Vector3(3.0f, -1.5f, -0.6f);
            boom2.transform.localPosition = new Vector3(7.7f, -6.8f, -0.6f);
            boom3.transform.localPosition = new Vector3(12.0f, -1.1f, -0.6f);

            tailCollider.tailColliderLeft.enabled = true;
            tailCollider.tailColliderRight.enabled = false;

            waveSpawnerPos.transform.position = new Vector3(2.0f, 0.15f, 0);
            bossGroup.transform.position = new Vector3(-16.0f, bossGroup.transform.position.y, bossGroup.transform.position.z);
            SprRen.flipX = true;
            TailSprRen.flipX = true;
        }
        else if (Manager.wave_RandomPos == 1)
        {
            boom1.transform.localPosition = new Vector3(6.06f, 0.72f, -0.6f);
            boom2.transform.localPosition = new Vector3(8.72f, -7.08f, -0.6f);
            boom3.transform.localPosition = new Vector3(13.72f, -3.58f, -0.6f);            

            tailCollider.tailColliderLeft.enabled = false;
            tailCollider.tailColliderRight.enabled = true;

            waveSpawnerPos.transform.position = new Vector3(-2.95f, 0.02f, 0);
            bossGroup.transform.position = new Vector3(-1.23f, bossGroup.transform.position.y, bossGroup.transform.position.z);
            SprRen.flipX = false;
            TailSprRen.flipX = false;
        }
    }

    public void wave()
    {        
        endToRand = false;
        CancelInvoke();
        StopAllCoroutines();
        Invoke("Attack", 2.0f);      
    }

    void Attack()
    {        
        Anim.SetTrigger("attack");
        Invoke("AttackStart", 1.0f);
    }

    void AttackStart()
    {
        attackTime = true;
        Invoke("Idle", 8.0f);
    }

    void Idle()
    {
        attackTime = false;
        Anim.SetTrigger("idle");
        Invoke("Init", 0.2f);
    }

    void Init()
    {
        Manager.initBool();
        animEnd = true;
        waveSpawner.oneTime = false;
        waveSpawner.oneTime1 = false;
    }
}
