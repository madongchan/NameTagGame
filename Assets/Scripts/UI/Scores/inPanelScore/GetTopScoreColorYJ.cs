using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GetTopScoreColorYJ : MonoBehaviour
{
    public Text showColorNor;
    public Text showColorBoss;

    bool isColorBoss = false;

    private void Update()
    {
        LoadColorNor();
        isColorBoss = System.Convert.ToBoolean(PlayerPrefs.GetInt("isColorBossGoal"));
        if (isColorBoss)
        {
            LoadColorBoss();
        }
    }
    public void LoadColorNor()
    {
        if (PlayerPrefs.HasKey("ColorNor"))
        {
            showColorNor.text = PlayerPrefs.GetInt("ColorNor").ToString();
        }
    }
    public void LoadColorBoss()
    {
        if (PlayerPrefs.HasKey("ColorBoss"))
        {
            showColorBoss.text = PlayerPrefs.GetInt("ColorBoss").ToString();
        }
    }
}
