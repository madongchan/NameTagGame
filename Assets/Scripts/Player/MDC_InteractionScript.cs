using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MDC_InteractionScript : MonoBehaviour
{
    public coatingItemYJ coatItem;
    public AudioSource Audio;
    public AudioClip heartLose; //플레이어 피격 사운드

    /// <summary>
    /// Update is called every frame, if the MonoBehaviour is enabled.
    /// </summary>
    private void Update()
    {
            
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        Scene scene = SceneManager.GetActiveScene();
        string sceneNmae = scene.name.Substring(0, 3);
        if (sceneNmae.Equals("nor"))//일반 스테이지
        {
            if (coatItem.isCoated == true)
            {
                return;
            }
            else if (other.gameObject.layer == 10)
            {
                InvincibilityLogic();
            }
        }
        else if (other.gameObject.layer == 10)//보스 스테이지
        {
            InvincibilityLogic();
        }
    }
    void OnCollisionStay2D(Collision2D other)
    {
        Scene scene = SceneManager.GetActiveScene();
        string sceneNmae = scene.name.Substring(0, 3);
        if (sceneNmae.Equals("nor"))//일반 스테이지
        {
            if (coatItem.isCoated == true)
            {

                return;
            }
            else if (other.gameObject.layer == 10)
            {
                InvincibilityLogic();
            }
        }
        else if (other.gameObject.layer == 10)//보스 스테이지
        {
            InvincibilityLogic();
        }
    }

    private void InvincibilityLogic()
    {
        if (!GameManager.instance.isBounciongTime && !GameManager.instance.BlinkTime && !GameManager.instance.isInvincibilityTime)
        {
            if (GameManager.instance.hp >= 1)
            {
                if (!Audio.isPlaying)
                {
                    Audio.clip = heartLose;
                    Audio.Play();
                }
                GameManager.instance.SubtractHP();
                GameManager.instance.isBounciongTime = true;
                GameManager.instance.BlinkTime = true;
                GameManager.instance.isInvincibilityTime = true;
            }
            GameManager.instance.UnBounciongTimeFun();
            GameManager.instance.UnBlinkTimeFun();
            GameManager.instance.UnInvincibilityFun();
        }
    }
    IEnumerator UnBounciongTime()
    {
        yield return new WaitForSeconds(1f);
        GameManager.instance.isBounciongTime = false;
    }
    IEnumerator UnBlinkTime()// 무적?�간 
    {
        yield return new WaitForSeconds(2.5f);
        GameManager.instance.BlinkTime = false;
    }
    IEnumerator UnInvincibilityTime()// 무적?�간 
    {
        yield return new WaitForSeconds(3f);
        GameManager.instance.isInvincibilityTime = false;
    }
}
