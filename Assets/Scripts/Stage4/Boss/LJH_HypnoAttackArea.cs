using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_HypnoAttackArea : MonoBehaviour
{
    // 초음파 공격 범위 스크립트

    public LJH_Stage4Boss Boss;

    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (Boss.HypnoRand == 0 && GameObject.Find("PlayerMod").transform.Find("ColorPlayerPrefab").gameObject.activeSelf == true ) // Blue
            {
                if (GameObject.Find("ColorPlayerPrefab").GetComponent<MDC_ColorChage>().colorTurnNum == 3) // Blue
                {
                    //Debug.Log("BLUE 색칠 성공");
                    this.gameObject.layer = 0;
                }
                else
                {
                    //Debug.Log("BLUE 색칠 실패");
                    this.gameObject.layer = 10;
                }
                    
            }
            else if (Boss.HypnoRand == 1 && GameObject.Find("PlayerMod").transform.Find("ColorPlayerPrefab").gameObject.activeSelf == true) // Green
            {
                if (GameObject.Find("ColorPlayerPrefab").GetComponent<MDC_ColorChage>().colorTurnNum == 2) // Green
                {
                    //Debug.Log("GREEN 색칠 성공");
                    this.gameObject.layer = 0;
                }
                else
                {
                    //Debug.Log("GREEN 색칠 실패");
                    this.gameObject.layer = 10;
                }
                    
            }
            else if (Boss.HypnoRand == 2 && GameObject.Find("PlayerMod").transform.Find("ColorPlayerPrefab").gameObject.activeSelf == true) // Red
            {
                if (GameObject.Find("ColorPlayerPrefab").GetComponent<MDC_ColorChage>().colorTurnNum == 1) // Red
                {
                    //Debug.Log("RED 색칠 성공");
                    this.gameObject.layer = 0;
                }
                else
                {
                    //Debug.Log("RED 색칠 실패");
                    this.gameObject.layer = 10;
                }
                    
            }
            else
            {                
                //Debug.Log("색칠 스킬 실패");
                this.gameObject.layer = 10;
            }
                

        }        
    }
}
