using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_MakerColor : MonoBehaviour
{
    public GameObject bossPos;
    public MDC_3StageBossMove bossScript;
    [HideInInspector] public MCD_CheckCamerViewObject makerPosition;
    private SpriteRenderer thisSprite;
    [SerializeField] Sprite[] makercolor;
    void Start()
    {
        bossScript = GameObject.Find("3StageBoss").GetComponent<MDC_3StageBossMove>();
        makerPosition = GameObject.Find("MainCamera").GetComponent<MCD_CheckCamerViewObject>();
        thisSprite = GetComponent<SpriteRenderer>();
    }
    void LateUpdate()
    {
        if (bossScript.nextMove == 1)
            transform.position = new Vector3(makerPosition.makerPositionX, makerPosition.makerPositionY, 0);
        else if (bossScript.nextMove == -1)
            transform.position = new Vector3(makerPosition.makerPositionX, makerPosition.makerPositionY, 0);
        transform.rotation = makerPosition.makerRotation;
        switch (bossScript.GiveRandomNumber())
        {
            case 1:
                thisSprite.sprite = makercolor[0];
                break;
            case 2:
                thisSprite.sprite = makercolor[1];
                break;
            case 3:
                thisSprite.sprite = makercolor[2];
                break;
        }
    }
}
