using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LJH_BossPopUp : MonoBehaviour
{
    public LJH_pageFlip pageFlip;
    public GameObject bossPopUp;
    public GameObject text;
    public bool bActive = false;
    public bool bTextFalse = false;


    void Update()
    {
        if (!bTextFalse)
        {
            if (!text.activeSelf)
            {
                Invoke("ActivePopUp", 0.8f);
                bTextFalse = true;
            }
        }

        if(bActive && Input.GetMouseButtonDown(0))
        {
            Time.timeScale = 1;
            bossPopUp.SetActive(false);            
        }
    }
    void   ActivePopUp()
    {
        bossPopUp.SetActive(true);
        Invoke("SetTimeZero", 0.5f);
    }

    void   SetTimeZero()
    {
        Time.timeScale = 0;
        // tab 가능하게        
        bActive = true;
    }
}
