using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_WindBarrier : MonoBehaviour
{
    public GameObject[] Barrier;
    private float spownTime;
    private MDC_WindBoss windBossScript;

    void Start()
    {
        windBossScript = GameObject.Find("WindBoss").GetComponent<MDC_WindBoss>();
        spownTime = Random.Range(1.0f, 7.0f);
    }

    // Update is called once per frame
    void Update()
    {
        if ((windBossScript.isStrong || windBossScript.isWeak) && !windBossScript.isBlinkEyes)
        {
            spownTime -= Time.deltaTime;
            if (spownTime <= 0)
            {
                spownTime = Random.Range(1.5f, 7.5f);
                if (spownTime > 7.5f)
                {
                    Instantiate(Barrier[0], this.transform.position, Quaternion.identity);
                }
                else
                {
                    if (Random.Range(1, 3) == 1)
                        Instantiate(Barrier[1], this.transform.position, Quaternion.identity);
                    else
                        Instantiate(Barrier[2], this.transform.position, Quaternion.identity);
                }
            }
        }
    }
}
