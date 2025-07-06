using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NJH_TextCon : MonoBehaviour
{
    public GameObject[] ostacles;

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
        if (collision.gameObject.CompareTag("Player"))
        {
            ostacles[0].SetActive(true);
            gameObject.SetActive(false);
            Invoke("falseCandy", 3.0f);
        }
    }

    void falseCandy()
    {
        ostacles[0].SetActive(false);
    }
}
