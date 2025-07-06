using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LJH_tailHitBorder : MonoBehaviour
{
    public LJH_Stage4_Boss2 Boss;
    public LJH_tail Boss_tail;
    public Slider hpSlider;

    private void Update()
    {
        if (hpSlider.value <= 0)
        {
            Destroy(this.gameObject);
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Boss_tail.isHit = true;
            //Debug.Log("¸Â¾Ò´Ù");           
        }

        if (collision.gameObject.CompareTag("border"))
        {
            if (Boss.tailMoveLeft && !Boss.tailMoveRight)
            {
                Boss.tailBorderCount++;
                Boss.tailMoveLeft = false;
                Boss.tailMoveRight = true;
            }
            else if (!Boss.tailMoveLeft && Boss.tailMoveRight)
            {
                Boss.tailBorderCount++;
                Boss.tailMoveLeft = true;
                Boss.tailMoveRight = false;
            }
        }
    }
}
