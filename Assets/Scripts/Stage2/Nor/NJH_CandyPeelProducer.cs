using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NJH_CandyPeelProducer : MonoBehaviour
{
    public GameObject CandyPeel;

    public static bool isPlay = true;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isPlay == true)
        {
            Instantiate(CandyPeel, new Vector2(transform.position.x, transform.position.y), transform.rotation);
            isPlay = false;
        }

        /*if (isPlay == true)
        {
            Instantiate(CandyPeel, new Vector2(transform.position.x, transform.position.y), transform.rotation);

            span = Random.Range(4.0f, 8.0f);

            Invoke("SpanObstacle", span);

            this.delta += Time.deltaTime;
            if (this.delta > this.span)
            {
                this.delta = 0;
                Instantiate(CandyPeel, new Vector2(transform.position.x, transform.position.y), transform.rotation);
            }
        }*/
    }
}
