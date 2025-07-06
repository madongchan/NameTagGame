using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NJH_NormalWireAttack : MonoBehaviour
{
    Slider HpSlider;
    GameObject SliderFillArea;
    BoxCollider2D BoxCollider;

    private void Awake()
    {
        SliderFillArea = GameObject.Find("Fill Area");
        HpSlider = GameObject.Find("Slider").GetComponent<Slider>();
        BoxCollider = GetComponent<BoxCollider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("FireBall"))
        {
            if(HpSlider.value > 0)
            {
                HpSlider.value -= 0.1f;
                BoxCollider.enabled = false;
            }
            else
            {
                SliderFillArea.SetActive(false);
            }
        }
    }
}
