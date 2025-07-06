using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NJH_Tag3Con : MonoBehaviour
{
    public GameObject[] ostacles;
    bool isCandyde = true; //사탕 없어졌는가.

    // Start is called before the first frame update
    void Start()
    {
        ostacles[0].SetActive(false);
        ostacles[1].SetActive(false);
        ostacles[2].SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && isCandyde == true)
        {
            ostacles[0].SetActive(true);
            ostacles[1].SetActive(true);
            ostacles[2].SetActive(true);
            NJH_CandyPeelProducer.isPlay = true;
            isCandyde = false;
            Invoke("falseCandy", 3.0f);
        }
    }

    void falseCandy()
    {
        ostacles[0].SetActive(false);
        ostacles[1].SetActive(false);
        ostacles[2].SetActive(false);
        isCandyde = true;
    }
}
