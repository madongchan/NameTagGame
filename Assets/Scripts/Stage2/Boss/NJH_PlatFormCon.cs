using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NJH_PlatFormCon : MonoBehaviour
{
    public Slider HpSlider;
    public GameObject SliderFillArea;

    private void Awake()
    {
        SliderFillArea = GameObject.Find("Fill Area");
        HpSlider = GameObject.Find("Slider").GetComponent<Slider>();
    }

    // Update is called once per frame
    void Update()
    {
        if(BossHoleCon.isOut == true)
        {
            if (HpSlider.value < 1.0f && HpSlider.value >= 0.75f)
            {
                gameObject.transform.localScale = new Vector3(0.85f, 1.0f, 1.0f);
            }
            if (HpSlider.value < 0.75f && HpSlider.value >= 0.5f)
            {
                gameObject.transform.localScale = new Vector3(0.70f, 1.0f, 1.0f);
            }
            if (HpSlider.value < 0.5f && HpSlider.value >= 0.25f)
            {
                gameObject.transform.localScale = new Vector3(0.5f, 1.0f, 1.0f);
            }
        }
    }
}
