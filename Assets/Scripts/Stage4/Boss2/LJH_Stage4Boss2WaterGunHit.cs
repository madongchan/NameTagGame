using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LJH_Stage4Boss2WaterGunHit : MonoBehaviour
{
    // 비활성화 시 Invoke Coroutine 정지
    void OnDisable()
    {
        CancelInvoke();
        //StopAllCoroutines();
    }

    public LJH_Stage4_Boss2 boss;
    
    public Slider WaterGunHitSlider;
    public Animator bossAnim;
    public Animator bossTailAnim;

    public bool isTiredWaterGun;
    
    void Update()
    {
        if (isTiredWaterGun)
        {
            if (WaterGunHitSlider.value > 0)
            {
                WaterGunHitSlider.value = 0;
            }
                
        }
        if (WaterGunHitSlider.value == 0)
        {
            boss.oneTimeActive = false;
            isTiredWaterGun = false;
        }
    }


    // anim trigger reset
    void initMotion()
    {
        boss.InitMotion();
        isTiredWaterGun = true;
        boss.TailAnim.ResetTrigger("idle");
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("FireBall"))
        {
            if (WaterGunHitSlider.value < 1.0f)
            {
                WaterGunHitSlider.value += 0.2f;
         
                //Debug.Log("물총");
            }                

            if (WaterGunHitSlider.value >= 1.0f)
            {
                //CancelInvoke();
                
                bossAnim.SetTrigger("tired");
                bossTailAnim.SetTrigger("idle");

                boss.InitMotionWater();
                boss.tail.transform.position = new Vector3(boss.tail.transform.position.x, boss.tail.transform.position.y, 2.5f);

                Invoke("initMotion", 2.0f);
            }
        }
    }
}
