using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_WindBackGround : MonoBehaviour
{
    public GameObject[] winds;
    private MDC_WindBoss windBossScript;
    bool isweakone1 = true, isweakone2 = true, isweakone3 = true;
    bool isstrongone1 = true, isstrongone2 = true, isstrongone3 = true;

    private void Start()
    {
        Invoke("StartWindBackGround", 2f);
        windBossScript = GameObject.Find("WindBoss").GetComponent<MDC_WindBoss>();
    }

    private void Update()
    {
        if (windBossScript.isWeak)
        {
            isstrongone1 = false;
            if (isweakone1)
            {
                StartCoroutine("weakWindBackGround1");
            }
        }
        else if (windBossScript.isStrong)
        {
            isweakone1 = false;
            if (isstrongone1)
            {
                StartCoroutine("strongWindBackGround1");
            }
        }
        // else
        // {
        //     foreach (var item in winds)
        //     {
        //         item.SetActive(false);
        //     }
        // }
    }
    //약풍
    IEnumerator weakWindBackGround1()
    {
        isweakone1 = false;
        yield return new WaitForSeconds(1.5f);
        winds[0].SetActive(true);
        if (isweakone2)
        {
            StartCoroutine("weakWindBackGround2");
            isweakone2 = false;
        }
        if (isweakone3)
        {
            StartCoroutine("weakWindBackGround3");
            isweakone3 = false;
        }
        isweakone1 = true;
    }
    IEnumerator weakWindBackGround2()
    {
        yield return new WaitForSeconds(2f);
        winds[1].SetActive(true);
        isweakone2 = true;
    }
    IEnumerator weakWindBackGround3()
    {
        yield return new WaitForSeconds(2.5f);
        winds[2].SetActive(true);
        isweakone3 = true;
    }
    //강풍
    IEnumerator strongWindBackGround1()
    {
        isstrongone1 = false;
        yield return new WaitForSeconds(0.5f);
        winds[0].SetActive(true);
        if (isstrongone2)
        {
            StartCoroutine("strongWindBackGround2");
            isstrongone2 = false;
        }
        if (isstrongone3)
        {
            StartCoroutine("strongWindBackGround3");
            isstrongone3 = false;
        }
        isstrongone1 = true;
    }
    IEnumerator strongWindBackGround2()
    {
        yield return new WaitForSeconds(1.5f);
        winds[1].SetActive(true);
        isstrongone2 = true;
    }
    IEnumerator strongWindBackGround3()
    {
        yield return new WaitForSeconds(2f);
        winds[2].SetActive(true);
        isstrongone3 = true;
    }
    //처음 시작 바람
    private void StartWindBackGround()
    {
        winds[0].SetActive(true);
    }
}
