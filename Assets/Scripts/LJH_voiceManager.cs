using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LJH_voiceManager : MonoBehaviour
{
    public bool isPlayer;
    public bool isChar;
    public Text text;

    void Update()
    {
        if (isPlayer == true)
        {
            if (isChar==false)
                text.color = new Color(255 / 255f, 255 / 255f, 255 / 255f, 255 / 255f);
            else if (isChar==true)
                text.color = new Color(108 / 255f, 210 / 255f, 245 / 255f, 255 / 255f);
        }
        else if (isPlayer == false)
        {
            if (SceneManager.GetActiveScene().name != "EndingCutScene")
                text.color = new Color(231 / 255f, 127 / 255f, 230 / 255f, 255 / 255f);
            else if (SceneManager.GetActiveScene().name == "EndingCutScene")
                text.color = new Color(129 / 255f, 238 / 255f, 173 / 255f, 255 / 255f);
        }
    }

}
