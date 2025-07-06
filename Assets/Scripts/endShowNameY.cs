using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class endShowNameY : MonoBehaviour
{
    public Text setNickname;
    public GameObject obj;

    private void Update()
    {
        if (obj.activeSelf)
        {
            setNickname.text = PlayerPrefs.GetString("Name");
            
        }

    }
    public void Load()
    {
        if (PlayerPrefs.HasKey("Name"))
        {
            Debug.Log("Ãâ·Â¿Ï");
            //setNickname.text = PlayerPrefs.GetString("Name");
            setNickname.text = "ÆëÇÏ";
        }
    }
}
