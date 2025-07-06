using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LJH_GoToBos2Stage : MonoBehaviour
{
    public LJH_Stage4Boss boss;
    public MDC_CameraFollow cam;

    public GameObject G_boss;
    public BoxCollider2D col;

    bool isOneTime = false;

    void Update()
    {
        if (boss.phase3)
        {
            if (isOneTime == false)
            {
                this.transform.position = new Vector3(this.transform.position.x, G_boss.transform.position.y + 230.0f, this.transform.position.z);
                cam.limitMaxY = G_boss.transform.position.y + 230.0f;
                col.enabled = true;
                isOneTime = true;
            }

        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene("bos2_Stage4");
        }
    }
}
