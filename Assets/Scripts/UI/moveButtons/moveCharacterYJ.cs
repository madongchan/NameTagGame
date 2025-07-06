using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class moveCharacterYJ : MonoBehaviour
{
    public Transform Player;
    public float Speed;
    bool rightBtn, leftBtn, Lkey, Rkey;

    private void Update()
    {
        // 키보드로 테스트 때문에 넣은 코드 입니다.
        if (Input.GetKeyDown(KeyCode.D))
        {
            Rkey = true;
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            Lkey = true;
        }
        if (Input.GetKeyUp(KeyCode.D))
        {
            Rkey = false;
        }
        if (Input.GetKeyUp(KeyCode.A))
        {
            Lkey = false;
        }
        //
        // 좌우 이동키
        if (rightBtn || Rkey)
        {
            Player.position += Vector3.right * Speed * Time.deltaTime;
        }
        if (leftBtn || Lkey)
        {
            Player.position += Vector3.left * Speed * Time.deltaTime;
        }
    }
    public void RightMoveUp()
    {
        rightBtn = false;
    }
    public void RightMoveDown()
    {
        rightBtn = true;
    }
    public void LeftMoveUp()
    {
        leftBtn = false;
    }
    public void LeftMoveDown()
    {
        leftBtn = true;
    }
}
