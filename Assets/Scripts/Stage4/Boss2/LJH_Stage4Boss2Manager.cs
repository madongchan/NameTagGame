using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LJH_Stage4Boss2Manager : MonoBehaviour
{
    // 비활성화 시 Invoke Coroutine 정지
    void OnDisable()
    {
        CancelInvoke();
        StopAllCoroutines();
    }

    [Header("BossObjects")]
    public GameObject upDownAtk;
    public GameObject slideAtk;
    public GameObject slideAtkTail;
    public GameObject waveAtk;
    public GameObject rushAtk;

    [Header("BossScripts")]
    public LJH_Stage4_Boss2 upDownAtkScript;
    public LJH_Stage4BossSlide slideAtkScript;
    public LJH_Stage4BossWave waveAtkScript;
    public LJH_Stage4RushAttack rushAtkScript;

    public float RandomAtk;

    // update에서 한번만 호출되게하는 Bool값
    bool oneTime = false;
    bool oneTime1 = false;
    bool oneTime2 = false;
    bool oneTime3 = false;
    bool oneTime4 = false;
    bool oneTime5 = false;

    //bool upDownAtkStart = false;
    //bool slideAtkStart = false;

    // boss가 살았는지 죽었는지 ,,
    bool isDeath = false;

    public Slider HpSlider;

    // 공격 좌,우 랜덤 위치
    [HideInInspector]
    public float wave_RandomPos;
    [HideInInspector]
    public float slide_RandomPos;

    //audio
    public AudioSource Audio;
    public AudioClip bossExp;
    public AudioClip bossFound;

    public GoalOfAllYJ isGoal;

    public float prevRandomAtk;


    void Awake()
    {
        prevRandomAtk = 9;
        Audio.clip = bossFound;
        Audio.Play();
    }

    void Update()
    {
        if (isDeath == false && // 살아있고
                               // 공격모션이 끝나고 Random으로 처리해도 되는지, 해당 모션이 활성화 되어있는지 판단
            ((upDownAtkScript.endToRand == true && upDownAtk.activeSelf) || 
            (slideAtkScript.endToRand == true && slideAtk.activeSelf && slideAtkTail.activeSelf)) ||
            (waveAtkScript.endToRand == true && waveAtk.activeSelf) || 
            (rushAtkScript.endToRand == true && rushAtk.activeSelf))
        {
            if (oneTime == false)
            {
                //if (prevRandomAtk != RandomAtk)
                //{
                //    RandomAtk = Random.Range(0, 4); // 0 1 2 3                 
                //    prevRandomAtk = RandomAtk;
                //}
                //else if (prevRandomAtk == RandomAtk)
                //{
                //    RandomAtk = 2;
                //}
                RandomAtk = Random.Range(0, 3); // 0 1 2 3        
                //RandomAtk = 0;

                // 버그 방지
                CancelInvoke();
                StopAllCoroutines();
                oneTime = true;

                if (RandomAtk == 0) // 내려치기 공격
                {
                    // acitve관리
                    upDownAtk.SetActive(true);
                    slideAtk.SetActive(false);
                    slideAtkTail.SetActive(false);
                    waveAtk.SetActive(false);
                    rushAtk.SetActive(false);

                    if (oneTime1==false)
                    {
                        // pos 초기화
                        upDownAtk.transform.position = new Vector3(0.0f, -15.0f, 0.0f);

                        Invoke("UPDOWNAtk", 0.5f);
                        
                        oneTime1 = true;
                    }
                    
                }
                else if (RandomAtk == 1) // 슬라이드 공격
                {
                    // 좌,우 랜덤 공격
                    slide_RandomPos = Random.Range(0, 2); // 0 1

                    // active 관리
                    upDownAtk.SetActive(false);
                    slideAtk.SetActive(true);
                    slideAtkTail.SetActive(true);
                    waveAtk.SetActive(false);
                    rushAtk.SetActive(false);

                    if (oneTime2 == false)
                    {
                        // pos 초기화                    
                        if (slide_RandomPos == 0)
                        {
                            slideAtk.transform.position = new Vector3(-24.0f, -2.7f, 0.0f);
                            slideAtkTail.transform.position = new Vector3(20.5f, 2.34f, 0.0f);
                        }
                        else if (slide_RandomPos == 1)
                        {
                            slideAtk.transform.position = new Vector3(24.5f, -2.7f, 0.0f);
                            slideAtkTail.transform.position = new Vector3(-20.5f, 2.34f, 0.0f);
                        }

                        //Invoke("SLIDEAtk", 0.5f);
                        SLIDEAtk();
                        oneTime2 = true;
                    }
                    
                }
                else if (RandomAtk == 2) // 초음파 공격
                {
                    // 좌,우 랜덤 공격
                    wave_RandomPos = Random.Range(0, 2); // 0 1

                    // active 관리
                    upDownAtk.SetActive(false);
                    slideAtk.SetActive(false);
                    slideAtkTail.SetActive(false);
                    waveAtk.SetActive(true);
                    rushAtk.SetActive(false);

                    if (oneTime3 == false)
                    {
                        // pos 초기화
                        if (wave_RandomPos == 0)
                            waveAtk.transform.position = new Vector3(-16.0f, -17.0f, 0.0f);
                        else if (wave_RandomPos == 1)
                            waveAtk.transform.position = new Vector3(-1.23f, -17.0f, 0.0f);

                        Invoke("WAVEAtk", 0.5f);
                        oneTime3 = true;
                    }

                }
                else if (RandomAtk == 3) // 대각선 공격
                {
                    // active 관리
                    upDownAtk.SetActive(false);
                    slideAtk.SetActive(false);
                    slideAtkTail.SetActive(false);
                    waveAtk.SetActive(false);
                    rushAtk.SetActive(true);

                    if (oneTime4 == false)
                    {
                        RUSHAtk();
                        oneTime4 = true;
                    }
                }
            }

        }

        if (HpSlider.value <= 0)
        {
            if (oneTime5 == false)
            {
                Audio.clip = bossExp;
                Audio.Play();

                oneTime5 = true;
            }

            isDeath = true;

        }

    }

    /*
     * 각각 공격모션 함수 호출
     */
    void UPDOWNAtk()
    {
        //upDownAtkStart = true;
        upDownAtkScript.endToRand = false;
        upDownAtkScript.startAttack();
        
    }

    void SLIDEAtk()
    {
        //slideAtkStart = true;
        slideAtkScript.endToRand = false;
        slideAtkScript.atkEnd = false;
        
    }

    void WAVEAtk()
    {
        waveAtkScript.wave();
        waveAtkScript.endToRand = false;
    }
    
    void RUSHAtk()
    {
        rushAtkScript.attackStart();
        rushAtkScript.endToRand = false;
    }
    // 초기화
    public void initBool()
    {       
        oneTime = false;
        oneTime1 = false;
        oneTime2 = false;
        oneTime3 = false;
        oneTime4 = false;

        //upDownAtkStart = false;
        //slideAtkStart = false;
    }

}
