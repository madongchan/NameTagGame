using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class followCoatScaleYJ : MonoBehaviour
{
    public GameObject followCoat;
    private GameObject parent;

    public float horizontalInput;

    private void Start()
    {
        parent = GameObject.FindWithTag("Player");
    }
    void FixedUpdate()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");

        if (followCoat.activeSelf == true)
        {

            //현재 부채일 경우 왼쪽/오른쪽 코팅 아이템 위치 변경 (x값)
            if ((GameManager.instance.isFanMod == true) && (GameManager.instance.isScissorsMod == true) && (GameManager.instance.isRightBtn == true || horizontalInput > 0.01f))
            {
                transform.position = new Vector2(parent.transform.position.x - (float)0.2, parent.transform.position.y + (float)0.2);
            }
            else if ((GameManager.instance.isFanMod == true) && (GameManager.instance.isScissorsMod == true) &&(GameManager.instance.isLeftBtn == true || horizontalInput < -0.01f))
            {
                transform.position = new Vector2(parent.transform.position.x + (float)0.2, parent.transform.position.y + (float)0.2);
            }

            //현재 물총일 경우 코팅 아이템 위치 변경 (x값), scale 변경
            if (GameManager.instance.isWaterMod == true)
            {
                this.transform.localScale = new Vector3(1f, 0.8f, 1f);
                //transform.position = new Vector2(parent.transform.position.x , parent.transform.position.y - (float)0.8);
            }

            else
            {
                this.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
                transform.position = new Vector2(parent.transform.position.x, parent.transform.position.y - (float)0.3);
            }
        }

    }
}
