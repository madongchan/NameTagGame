using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_4StageBossBg : MonoBehaviour
{
    [Header ("BackGround")]
    public GameObject leftBg;
    public GameObject midBg;
    public GameObject rightBg;

    [Header("BackGround Collider")]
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

            if (leftCollider)
            {
                leftBg.transform.position = new Vector3(leftBg.transform.position.x, midBg.transform.position.y - 43.0f, 30.0f);

                midcol.SetActive(true);
                leftcol.SetActive(false);
                rightcol.SetActive(false);
            }
                
            if (rightCollider)
            {
                leftBg.transform.position = new Vector3(leftBg.transform.position.x, rightBg.transform.position.y + 43.0f, 30.0f);
                
                midcol.SetActive(true);
                leftcol.SetActive(false);
                rightcol.SetActive(false);
            }
        }
    }
}
