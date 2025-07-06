using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class newjumpBtnYJ : MonoBehaviour
{
    void Update()
    {
        InputUiBtn(-1);
    }

    public void InputUiBtn(int btn) //Onclick에 적용시킬 함수
    {
        if (btn == 0)// 매개변수 비교 0일경우 버튼클릭이므로
        {
            btn = -1;
            JumpClick();
            return;
        }
    }
    private void JumpClick()
    {
        if (GameManager.instance.isSkillBtn == false)
        {
            GameManager.instance.isJumpBtn = true;
        }
    }
}
