using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Thermometer : MonoBehaviour
{
    public GameObject breakDown;
    public GameObject warning;
    public GameObject cooling;
    public GameObject stage_platform_hot;
    public Sprite Break_Thermo;
    public Sprite Temperature_nice;
    public float windCount;
    private bool isWaterBallTouchme = false;
    
    public GameObject L;
    public GameObject R;
    public GameObject[] M;
    public Sprite LIMG;
    public Sprite RIMG;
    public Sprite MIMG;

    // Start is called before the first frame update
    void Start()
    {
        windCount = 5;
    }

    // Update is called once per frame
    void Update()
    {
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "FireBall" && !isWaterBallTouchme)
        {
            Destroy(warning);
            isWaterBallTouchme = true;
            this.GetComponent<SpriteRenderer>().sprite = Break_Thermo;
            breakDown.SetActive(true);
        }
        if (isWaterBallTouchme)
        {
            this.tag = "bgCollider";
        }

        if (collision.gameObject.CompareTag("Wind") && windCount > 0)
        {
            windCount--;
            if (!isWaterBallTouchme)
                cooling.SetActive(true);

            if (windCount == 0)
            {
                Destroy(warning);
                stage_platform_hot.tag = "Ground";
                breakDown.SetActive(false);
                this.GetComponent<SpriteRenderer>().sprite = Temperature_nice;

                L.GetComponent<SpriteRenderer>().sprite = LIMG;
                R.GetComponent<SpriteRenderer>().sprite = RIMG;
                foreach (var item in M)
                {
                    item.GetComponent<SpriteRenderer>().sprite = MIMG;
                }
            }
        }
    }
}
