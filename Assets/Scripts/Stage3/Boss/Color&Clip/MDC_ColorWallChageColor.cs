using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
public class MDC_ColorWallChageColor : MonoBehaviour
{
    private MDC_CliptPatten clippatten;
    private SpriteRenderer thisSprite;
    public int colorwallUnDuplicate = 0;
    bool one = true;
    [SerializeField] Sprite[] colorWallSprite;
    void Start()
    {
        thisSprite = GetComponent<SpriteRenderer>();
        clippatten = GameObject.Find("ClipPattenControler").GetComponent<MDC_CliptPatten>();
        GetRandomNumber();
        if (colorwallUnDuplicate == 1)
        {
            thisSprite.sprite = colorWallSprite[0];
            this.tag = "redwall";
        }
        else if (colorwallUnDuplicate == 2)
        {
            thisSprite.sprite = colorWallSprite[1];
            this.tag = "greenwall";
        }
        else
        {
            thisSprite.sprite = colorWallSprite[2];
            this.tag = "bluewall";
        }
    }

    void Update()
    {
        if (!clippatten.isColorWallMoving && one)
        {
            GetRandomNumber();
            if (colorwallUnDuplicate == 1)
            {
                thisSprite.sprite = colorWallSprite[0];
                this.tag = "redwall";
            }
            else if (colorwallUnDuplicate == 2)
            {
                thisSprite.sprite = colorWallSprite[1];
                this.tag = "greenwall";
            }
            else
            {
                thisSprite.sprite = colorWallSprite[2];
                this.tag = "bluewall";
            }
            one = false;
        }
        if (clippatten.isColorWallMoving == true)
        {
            one = true;
        }
    }

    private int GetRandomNumber() //*전에 쓰던 값 제외한 랜덤 값 반환
    {
        colorwallUnDuplicate = Random.Range(1, 4);
        return colorwallUnDuplicate;
    }
}
