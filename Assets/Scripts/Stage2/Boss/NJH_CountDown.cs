using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NJH_CountDown : MonoBehaviour
{
    public Animator anim;
    public MDC_WindBoss windboss;
    public GameObject waterPlayer;
    public GameObject fanPlayer;
    public GameObject colorPlayer;
    public GameObject scissorPlayer;

    public GameObject[] cameraMod;

    public Slider hpSlider;

    public GameObject blackCanvas;
    void Update()
    {
        if (BossHoleCon.countOn == true)
        {
            BossHoleCon.countOn = false;
            Invoke("MoveToOut", 8.5f);
            //blackCanvas.SetActive(true);
            //Invoke("BlackCanvas", 0.3f);
        }

        if (hpSlider.value <= 0)
        {
            BossHoleCon.countOn = false;
            //blackCanvas.SetActive(true);
            //Invoke("BlackCanvas", 0.3f);
            Invoke("MoveToOutNow", 0.1f);
        }
    }

    void Start()
    {
        blackCanvas.SetActive(false);
    }

    void MoveToOut()
    {
        BossHoleCon.isOut = true;
        ButtonOpen.isStun = false;
        anim.SetTrigger("gotoout");
        windboss.isStrongAndWeakAnimation = true;

        waterPlayer.transform.position = new Vector3(-18.9f, -3.9f, 0);
        fanPlayer.transform.position = new Vector3(-18.9f, -3.9f, 0);
        colorPlayer.transform.position = new Vector3(-18.9f, -3.9f, 0);
        scissorPlayer.transform.position = new Vector3(-18.9f, -3.9f, 0);

        cameraMod[0].SetActive(false);
        cameraMod[1].SetActive(true);
        cameraMod[2].SetActive(true);

        blackCanvas.SetActive(true);
        Invoke("BlackCanvas", 0.3f);

        //BossHoleCon.wireOn = false;
    }

    void MoveToOutNow()
    {
        BossHoleCon.isOut = true;
        ButtonOpen.isStun = false;
        anim.SetTrigger("Dead");

        waterPlayer.transform.position = new Vector3(-1.0f, -3.9f, 0);
        fanPlayer.transform.position = new Vector3(-1.0f, -3.9f, 0);
        colorPlayer.transform.position = new Vector3(-1.0f, -3.9f, 0);
        scissorPlayer.transform.position = new Vector3(-1.0f, -3.9f, 0);

        cameraMod[0].SetActive(false);
        cameraMod[1].SetActive(true);
        cameraMod[2].SetActive(true);

        //blackCanvas.SetActive(true);
        //Invoke("BlackCanvas", 0.3f);
    }

    void BlackCanvas()
    {
        blackCanvas.SetActive(false);
    }
}
