using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LJH_BossHP : MonoBehaviour
{
    public LJH_Stage4Boss boss;
    
    public Slider HPSlider;


    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Word") && !boss.phase2 && !boss.phase3)
        {
            HPSlider.value -= 0.2f;
        }

        if(collision.gameObject.CompareTag("attackChalk") && boss.phase2 && !boss.phase3)
        {
            HPSlider.value -= 0.25f;
            Destroy(collision.gameObject);
        }
    }

}
