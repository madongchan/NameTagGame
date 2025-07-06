using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_WindBarriersMove : MonoBehaviour
{
    public float speed;
    private Rigidbody2D rb;
    public GameObject[] barrierImages;
    public bool ismove = true;
    MDC_WindBoss windBossScript;
    void Start()
    {
        rb = this.gameObject.GetComponent<Rigidbody2D>();
        windBossScript = GameObject.Find("WindBoss").GetComponent<MDC_WindBoss>();
        if (windBossScript.isStrong)
        {
            speed = Random.Range(12, 17);
        }
        else if (windBossScript.isWeak)
        {
            speed = Random.Range(5, 10);
        }
        else
        {
            speed = 0;
        }
        Destroy(this.gameObject, 10f);
    }

    // Update is called once per frame
    void Update()
    {
        if (ismove)
        {
            foreach (var item in barrierImages)
            {
                item.transform.Rotate(0, 0, -Time.deltaTime * speed * 5f, Space.Self);
            }
            this.transform.Translate(Vector3.left * Time.deltaTime * speed);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("FireBall") && (this.gameObject.name.Equals("ac_dust(Clone)") || this.gameObject.name.Equals("CandyPeel(Clone)")))
        {
            ismove = false;
            rb.gravityScale = 1;
            rb.velocity = new Vector3(0, 5f, 0);
            gameObject.layer = 0;
        }
    }
}
