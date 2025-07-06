using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_PlayerBlink : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    Color color;
    private void Awake()
    {
        spriteRenderer = this.gameObject.GetComponent<SpriteRenderer>();
        //color.a = 0;
        //spriteRenderer.color = color;
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.instance.hp >= 1 && GameManager.instance.BlinkTime)//체력이 한칸 남았을 때 공격 받으면 죽으니까 목숨이 2개일 때 까지만 깜빡깜빡
        {
            StartCoroutine("BlinkTime");
        }
        if (!GameManager.instance.BlinkTime)
        {
            //*Alpha Effect End
            spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 1f);
        }
    }

    IEnumerator BlinkTime()
    {
        while (GameManager.instance.BlinkTime)
        {
            //Alpha Effect
            yield return new WaitForSeconds(0.15f);
            spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g,spriteRenderer.color.b,0.35f);
            yield return new WaitForSeconds(0.15f);
            spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 0.7f);
        }
        //Alpha Effect End
        //spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 1f);
        yield return null;
    }
}
