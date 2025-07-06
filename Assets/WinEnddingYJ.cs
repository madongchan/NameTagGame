using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WinEnddingYJ : MonoBehaviour
{
    public GameObject ths;
    public GameObject etc1;
    public GameObject etc2;

    public GameObject obj_bg;
    Image bgI;

    public bool isTimeToCredit = false;
    public bool istap = false;

    float fadeCount = 0;
    float fadeoutC = 1;

    private void Start()
    {
        etc1.SetActive(false);
        etc2.SetActive(false);
        obj_bg.SetActive(false);

        //obj_bg = GameObject.Find("creditBgI");
        bgI = obj_bg.GetComponent<Image>();
    }
    private void Update()
    {
        if (ths.activeSelf)
        {
            Invoke("opacity", 3.0f);            
            Invoke("reOpacity", 23.0f);
            Invoke("showText", 29.0f);
        }
    }
    void opacity()
    {
        StartCoroutine(FirstCoroutine());
    }
    IEnumerator FirstCoroutine()
    {
        
        obj_bg.SetActive(true);
        

        while (fadeCount <= 1.0f)
        {
            fadeCount += 0.01f;
            yield return new WaitForSeconds(0.01f);
            bgI.color = new Color(0, 0, 0, fadeCount);
            Debug.Log(bgI.color.a);
        }

        isTimeToCredit = true;
        yield break;
    }
    void reOpacity()
    {
        StartCoroutine(SecondCoroutine());
    }
    IEnumerator SecondCoroutine()
    {
        isTimeToCredit = false;
        istap = true;
        yield return new WaitForSeconds(1.6f);

        while (fadeoutC >= 0.0f)
        {
            fadeoutC -= 0.01f;
            yield return new WaitForSeconds(0.01f);
            bgI.color = new Color(0, 0, 0, fadeoutC);
            //Debug.Log(bgI.color.a);
        }
        yield break;
    }
    void showText()
    {

        Debug.Log("3");
        //istap = false;
        etc1.SetActive(true);
        etc2.SetActive(true);
    }
}
