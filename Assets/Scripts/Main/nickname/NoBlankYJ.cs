using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.UI;

public class NoBlankYJ : MonoBehaviour
{
    public InputField inputNickname;
    public Button gameStart;
    public void noBlank()
    {
        if (inputNickname.text == "")
        {
            //inputNickname.placeholder.text
            inputNickname.placeholder.GetComponent<Text>().text = "닉네임은 비워둘 수 없습니다";
            gameStart.interactable = false;
        }
        else
        {
            gameStart.interactable = true;
        }
    }
}
