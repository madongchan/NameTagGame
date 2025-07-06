using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class settingBtnYJ : MonoBehaviour
{
    public GameObject settingScreen;

    private void Start()
    {
        settingScreen.SetActive(false);
    }
    public void ShowSettingScreen()
    {
        settingScreen.SetActive(true);
    }
    public void HideSettingScreen()
    {
        settingScreen.SetActive(false);
    }
}
