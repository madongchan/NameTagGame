using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NJH_DDONGControl1 : MonoBehaviour
{
    public GameObject DDong;
    float span;
    float delta;

    bool isPlay = true;

    // Start is called before the first frame update
    void Start()
    {
        delta = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if(isPlay == true)
        {
            span = Random.Range(4.0f, 7.0f);

            //Invoke("SpanObstacle", span);

            this.delta += Time.deltaTime;
            if (this.delta > this.span)
            {
                this.delta = 0;
                Instantiate(DDong, new Vector2(transform.position.x, transform.position.y), transform.rotation);
                //GameObject go = Instantiate(DDong) as GameObject;
                //float px = Random.Range(-6.0f, 6.0f);
                //go.transform.position = new Vector3(px, 5.5f, 0.0f);
            }
        }
    }
}
