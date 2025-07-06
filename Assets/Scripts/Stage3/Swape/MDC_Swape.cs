using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using UnityEngine.SceneManagement;

public class MDC_Swape : MonoBehaviour
{
    private SpriteRenderer SwampB;
    public SpriteRenderer SwampF;
    public int ColorSwapeUnDuplicate = 0;
    [SerializeField] Sprite[] ColorSwapeBSprite;
    [SerializeField] Sprite[] ColorSwapeFSprite;

    void Start()
    {
        SwampB = GetComponent<SpriteRenderer>();
        GetRandomNumber();
        if (ColorSwapeUnDuplicate == 1)
        {
            SwampB.sprite = ColorSwapeBSprite[0];
            SwampF.sprite = ColorSwapeFSprite[0];
            this.tag = "redswape";
        }
        else if (ColorSwapeUnDuplicate == 2)
        {
            SwampB.sprite = ColorSwapeBSprite[1];
            SwampF.sprite = ColorSwapeFSprite[1];
            this.tag = "greenswape";
        }
        else
        {
            SwampB.sprite = ColorSwapeBSprite[2];
            SwampF.sprite = ColorSwapeFSprite[2];
            this.tag = "blueswape";
        }
    }
    private int GetRandomNumber() //* 랜덤 값 반환
    {
        ColorSwapeUnDuplicate = Random.Range(1, 4);
        return ColorSwapeUnDuplicate;
    }
}
