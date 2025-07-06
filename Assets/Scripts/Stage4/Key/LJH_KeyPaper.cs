using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_KeyPaper : MonoBehaviour
{
    public GameObject paper;
    public GameObject key;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("CutRange"))
        {
            paper.SetActive(false);
            key.SetActive(true);
        }
    }

}
