using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonOpen : MonoBehaviour
{
    public Animator anim;
    public static bool isStun = false;
    public MDC_WindBoss windBossScript;
    // Start is called before the first frame update
    void Start()
    {
        windBossScript = GameObject.Find("WindBoss").GetComponent<MDC_WindBoss>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("WindRange"))
        {
            if (MDC_WindBoss.isTired)
            {
                windBossScript.isWeak = false;
                windBossScript.isStrong = false;
                anim.SetTrigger("stun");
                isStun = true;
            }
        }
    }
}
