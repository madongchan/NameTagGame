using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossHoleCon : MonoBehaviour
{
    public GameObject[] CameraMod;
    public GameObject fanplayer;
    public static bool isOut = true; //플레이어가 바깥에 있으면
    public static bool wireOn = false;
    public static bool countOn = false;

    public GameObject blackCanvas;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            CameraMod[0].SetActive(false);
            CameraMod[1].SetActive(true);
            CameraMod[2].SetActive(false);  //배경
            isOut = false;
            wireOn = true;
            fanplayer.transform.position = new Vector3(93.5f, -3.5f, 0);
            countOn = true;

            blackCanvas.SetActive(true);
            Invoke("BlackCanvas", 0.3f);
        }
    }
    void Start()
    {
        CameraMod[0].SetActive(true);
        CameraMod[1].SetActive(false);
        CameraMod[2].SetActive(true);

        blackCanvas.SetActive(false);
    }

    void BlackCanvas()
    {
        blackCanvas.SetActive(false);
    }
}
