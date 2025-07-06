using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MDC_WindBoss : MonoBehaviour
{
    void OnDisable()
    {
        CancelInvoke();
        StopAllCoroutines();
    }

    Animator anim;
    float randomCount;
    float randomAni;
    public bool isStrong, isWeak, isBlinkEyes;
    public static bool isTired;
    float timer;
    bool isRandomAnimationPermit = true; //* 강약풍 애니메이션 랜덤결정을 한번만 하게 하는 변수
    [HideInInspector] public bool isStrongAndWeakAnimation = true; //* 강약풍 애니메이션 진행할 수 있는지 확인하는 변수
    bool isTiredAnimation = true; //* 지친 애니메이션 진행할 수 있는지 확인하는 변수
    bool initTimerAndRandomCount = true;

    public Slider hpSlider;   //보스 hp 0 됐을 때 사망 애니메이션
    public GameObject SmashIcon; //보스 Tired일때 나타나게

    public GameObject boom1;   //보스 사망 시 폭탄 애니메이션
    public GameObject boom2;
    public GameObject boom3;
    public GameObject boom4;

    public Animator a_boom1;
    public Animator a_boom2;
    public Animator a_boom3;
    public Animator a_boom4;

    bool isOneTime = false;
    bool isOneTime1 = false;

    public AudioSource Audio;
    public AudioClip bossDead;
    public AudioClip fanSound; // 실외기 켜지는 소리
    private bool onefanSound = true;
    public AudioClip stunSound; // 실외기 스턴 소리
    private bool oneStunSound = true;

    public GoalOfAllYJ isGoal;
    void Start()
    {
        anim = GetComponent<Animator>();
        timer = 0;
        randomCount = Random.Range(3.0f, 7.0f);
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (!ButtonOpen.isStun)
        {
            if (onefanSound)
            {
                Audio.clip = fanSound;
                Audio.Play();
                onefanSound = false;
            }
            WindBossAnimation();

            oneStunSound = true;
        }
        else
        {
            //아마 한번만 작동되게 해야될듯
            if (oneStunSound)
            {
                Audio.clip = stunSound;
                Audio.Play();
                onefanSound = true;
                oneStunSound = false;
            }
        }
    }

    private void WindBossAnimation()
    {
        if (isStrongAndWeakAnimation == true)
        {
            timer += Time.deltaTime;
            if (timer > 2f)
            {
                if (isRandomAnimationPermit == true)
                {
                    if (!(Random.Range(1, 4) == 1))
                    {
                        anim.SetTrigger("Weak");
                        isBlinkEyes = false;
                        isStrong = false;
                        isWeak = true;
                        isTired = false;
                        SmashIcon.SetActive(false);
                        //Debug.Log("약풍");
                    }
                    else
                    {
                        anim.SetTrigger("Strong");
                        isBlinkEyes = false;
                        isWeak = false;
                        isStrong = true;
                        isTired = false;
                        SmashIcon.SetActive(false);
                        //Debug.Log("강풍");
                    }
                    isRandomAnimationPermit = false;
                }
            }
            else
            {
                isBlinkEyes = true;
                isTired = false;
                SmashIcon.SetActive(false);
            }
        }
        else
        {
            if (isTiredAnimation == true)
            {
                anim.SetTrigger("Tired");
                isBlinkEyes = false;
                isWeak = false;
                isStrong = false;
                isTired = true;
                SmashIcon.SetActive(true);
            }
            else
            {
                if (initTimerAndRandomCount == true)
                {
                    timer = 0;
                    randomCount = Random.Range(3.0f, 7.0f);
                    isStrongAndWeakAnimation = true;
                    initTimerAndRandomCount = false;
                }
            }
        }

        if (hpSlider.value <= 0)
        {
            anim.SetTrigger("Dead");
            isStrongAndWeakAnimation = false;
            isTiredAnimation = false;
            isWeak = false;
            isStrong = false;
            isTired = false;
            isBlinkEyes = false;

            if (isOneTime1 == false)
            {
                CancelInvoke();
                StopAllCoroutines();

                // Boom Anim Start
                //BoxAnim.Anim.SetBool("isUpDown", false);
                boom1.SetActive(true);
                a_boom1.SetTrigger("isBoom");
                Invoke("f_boom2", 0.5f);
                // Debug.Log("1?");
                isOneTime1 = true;
            }

            if (isOneTime == false)
            {
                Audio.clip = bossDead;
                Audio.Play();
                isOneTime = true;
            }
        }
    }

    void f_boom2()
    {
        // Debug.Log("2?");
        boom1.SetActive(false);
        boom2.SetActive(true);
        a_boom2.SetTrigger("isBoom");
        //Audio.Play();
        Invoke("f_boom3", 0.5f);
    }
    void f_boom3()
    {
        boom2.SetActive(false);
        boom3.SetActive(true);
        a_boom3.SetTrigger("isBoom");
        //Audio.Play();
        Invoke("f_boom4", 0.5f);

    }

    void f_boom4()
    {
        boom3.SetActive(false);

        boom4.SetActive(true);
        a_boom4.SetTrigger("isBoom");
        //Audio.Play();
        Invoke("boomClear", 0.5f);

    }

    void boomClear()
    {
        CancelInvoke();
        StopAllCoroutines();

        isGoal.isGoal = true;
        isGoal.isBossGoal = true;
        isGoal.isWindBoss = true;
        GameManager.instance.isWindBossGoal = true;
        GameManager.instance.isWindGoal = true;
        PlayerPrefs.SetInt("isWindBossGoal", System.Convert.ToInt16(GameManager.instance.isWindBossGoal));
    }

    public void EndStrongAndWeakAnimation()
    {
        isStrongAndWeakAnimation = false;
        isTiredAnimation = true;
        isRandomAnimationPermit = true;
        initTimerAndRandomCount = true;
    }
    public void EndTiredAnimation()
    {
        isTiredAnimation = false;
    }
}
