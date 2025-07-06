using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_ChalkCollider : MonoBehaviour
{
    public GameObject chalk;

    void Start()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // ºÎÃ¤Âû½Ï °ø°Ý
        if (collision.gameObject.CompareTag("JumpAttack")
            && GameObject.Find("bos_Stage4_Silther").GetComponent<LJH_Stage4Boss>().phase2)
        {
            chalk.gameObject.layer = 0;
        }
    }
}
