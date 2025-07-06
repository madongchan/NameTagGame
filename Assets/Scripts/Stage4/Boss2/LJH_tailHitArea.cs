using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class LJH_tailHitArea : MonoBehaviour
{

    // 비활성화 시 Invoke Coroutine 정지
    void OnDisable()
    {
        CancelInvoke();
        //StopAllCoroutines();
    }
    [Header ("Boss Attack Object")]
    public GameObject upDownAtk;
    public GameObject slidetailAtk;
    public GameObject waveAtk;

    [Header ("Boss Animator")]
    public Animator bossAnim;
    public Animator bossTailAnim;
        
    public Rigidbody2D bossRigid;

    public Slider HpSlider;

    [Header ("UpDown Attack Boom")]
    public GameObject boom1;
    public GameObject boom2;
    public GameObject boom3;

    public Animator a_boom1;
    public Animator a_boom2;
    public Animator a_boom3;

    [Header ("Slide Attack Boom")]
    public GameObject boom4;
    public GameObject boom5;
    public GameObject boom6;

    public Animator a_boom4;
    public Animator a_boom5;
    public Animator a_boom6;

    [Header ("Wave Attack Boom")]
    public GameObject boom7;
    public GameObject boom8;
    public GameObject boom9;

    public Animator a_boom7;
    public Animator a_boom8;
    public Animator a_boom9;

    public AudioSource Audio;
    public AudioClip bossExp;

    public GoalOfAllYJ isGoal;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("CutRange"))
        {
            if (HpSlider.value >= 0)                
                HpSlider.value -= 0.05f;
            
            bossAnim.SetTrigger("damaged");

            if (slidetailAtk.activeSelf)
                bossTailAnim.SetTrigger("Damaged");

            if (HpSlider.value <= 0)
            {
                bossAnim.SetTrigger("dead");
                bossTailAnim.SetTrigger("dead");
                Audio.clip = bossExp;
                Audio.Play();

                // 폭발 애니메이션 ㄱㄱ
                if (upDownAtk.activeSelf == true)
                {
                    boom1.SetActive(true);
                    a_boom1.SetTrigger("isBoom");
                    Invoke("f_boom2", 0.5f);
                }
                else if (slidetailAtk.activeSelf == true)
                {
                    boom4.SetActive(true);
                    a_boom4.SetTrigger("isBoom");
                    Invoke("f_boom4", 0.5f);
                }
                else if (waveAtk.activeSelf == true)
                {
                    boom7.SetActive(true);
                    a_boom7.SetTrigger("isBoom");
                    Invoke("f_boom7", 0.5f);
                }
            }
                
        }
    }

    // UPDOWN

    void f_boom2()
    {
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
        Invoke("f_boom3_1", 0.5f);
    }

    void f_boom3_1()
    {
        boom3.SetActive(false);
        boom1.SetActive(true);
        a_boom1.SetTrigger("isBoom");
        Audio.Play();
        Invoke("boomClear", 0.5f);
    }

    // SlIDE

    void f_boom4()
    {
        boom4.SetActive(false);
        boom5.SetActive(true);
        a_boom5.SetTrigger("isBoom");
        Audio.Play();
        Invoke("f_boom5", 0.5f);
    }
    void f_boom5()
    {
        boom5.SetActive(false);
        boom6.SetActive(true);
        a_boom6.SetTrigger("isBoom");
        Audio.Play();
        Invoke("f_boom6", 0.5f);
    }

    void f_boom6()
    {
        boom6.SetActive(false);
        boom4.SetActive(true);
        a_boom4.SetTrigger("isBoom");
        Audio.Play();
        Invoke("boomClear", 0.5f);
    }

    // WAVE

    void f_boom7()
    {
        boom7.SetActive(false);
        boom8.SetActive(true);
        a_boom8.SetTrigger("isBoom");
        Audio.Play();
        Invoke("f_boom8", 0.5f);
    }
    void f_boom8()
    {
        boom8.SetActive(false);
        boom9.SetActive(true);
        a_boom9.SetTrigger("isBoom");
        Audio.Play();
        Invoke("f_boom9", 0.5f);
    }

    void f_boom9()
    {
        boom9.SetActive(false);
        boom7.SetActive(true);
        a_boom7.SetTrigger("isBoom");
        Audio.Play();
        Invoke("boomClear", 0.5f);
    }


    void boomClear()
    {
        CancelInvoke();
        StopAllCoroutines();

        isGoal.isGoal = true;
        isGoal.isBossGoal = true;
        isGoal.isSciBoss = true;
        GameManager.instance.isClassBossGoal = true;
        GameManager.instance.isClassGoal = true;
        PlayerPrefs.SetInt("isScissorBossGoal", System.Convert.ToInt16(GameManager.instance.isClassBossGoal));

    }

}
