using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_Stage4BossPlatform : MonoBehaviour
{
    // 비활성화 시 Invoke Coroutine 정지
    void OnDisable()
    {
        CancelInvoke();
        //StopAllCoroutines();
    }

    public Animator Anim;
    public GameObject Platform;
        

    private void OnTriggerStay2D(Collider2D collision)
    {
        // 플러그가 바닥 부심
        if (collision.gameObject.tag == "Plug")
        {
            Anim.SetTrigger("Break");
            //Destroy(Platform, 0.2f);
            Invoke("falsePlatform", 0.2f);            
        }
    }

    void falsePlatform()
    {
        Platform.gameObject.SetActive(false);
        Invoke("resetPlatform", 2.0f);
    }

    void resetPlatform()
    {
        Platform.gameObject.SetActive(true);
    }
}
