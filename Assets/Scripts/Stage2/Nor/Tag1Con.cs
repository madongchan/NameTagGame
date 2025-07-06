using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tag1Con : MonoBehaviour
{
    public GameObject[] ostacles;
    bool isCandyde = true; //���� �������°�.
    
    // Start is called before the first frame update
    void Start()
    {
        ostacles[0].SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player") && isCandyde == true)
        {
            ostacles[0].SetActive(true);
            NJH_CandyPeelProducer.isPlay = true;
            isCandyde = false;
            Invoke("falseCandy", 3.0f);
        }
    }

    void falseCandy()
    {
        ostacles[0].SetActive(false);
        isCandyde = true;
    }
}
