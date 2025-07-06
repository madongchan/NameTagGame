using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GetTopScoreYJ : MonoBehaviour
{
    public Text showWaterNor;
    public Text showWaterBoss;
    bool isWaterBoss = false;

    private void Update()
    {
        LoadWaterNor();
        isWaterBoss = System.Convert.ToBoolean(PlayerPrefs.GetInt("isWaterBossGoal"));
        if (isWaterBoss)
        {
            LoadWaterBoss();
        }
    }
    public void LoadWaterNor()
    {
        if (PlayerPrefs.HasKey("WaterNor"))
        {
            showWaterNor.text = PlayerPrefs.GetInt("WaterNor").ToString();

        }
    }
    public void LoadWaterBoss()
    {
        if (PlayerPrefs.HasKey("WaterBoss"))
        {
            showWaterBoss.text = PlayerPrefs.GetInt("WaterBoss").ToString();
        }
    }
}
