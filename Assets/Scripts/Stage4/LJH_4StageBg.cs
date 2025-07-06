using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_4StageBg : MonoBehaviour
{
    [Header ("Background")]
    public GameObject leftBg;
    public GameObject midBg;
    public GameObject rightBg;

    [Header("Background Collider")]
    public GameObject midcol;
    public GameObject leftcol;
    public GameObject rightcol;

    public bool midCollider;
    public bool leftCollider;
    public bool rightCollider;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {            
            if (midCollider)
            {                
                midcol.SetActive(false);
                leftcol.SetActive(true);
                rightcol.SetActive(true);
            }

            if (rightCollider)
            {
                leftBg.transform.position = new Vector3(midBg.transform.position.x - 51.0f, leftBg.transform.position.y, 30.0f);

                midcol.SetActive(true);
                leftcol.SetActive(false);
                rightcol.SetActive(false);
            }
                

            if (leftCollider)
            {
                leftBg.transform.position = new Vector3(rightBg.transform.position.x + 51.0f, leftBg.transform.position.y, 30.0f);

                midcol.SetActive(true);
                leftcol.SetActive(false);
                rightcol.SetActive(false);
            }                
        }
    }


}
