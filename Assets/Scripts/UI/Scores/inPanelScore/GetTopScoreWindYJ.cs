using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GetTopScoreWindYJ : MonoBehaviour
{
    public Text showWindNor;
    public Text showWindBoss;
    bool isWindBoss = false;

    private void Update()
    {
        LoadWindNor();
        isWindBoss = System.Convert.ToBoolean(PlayerPrefs.GetInt("isWindBossGoal"));
        if (GameManager.instance.isWindGoal)
        {
            LoadWindBoss();
        }
    }
    public void LoadWindNor()
    {
        if (PlayerPrefs.HasKey("WindNor"))
        {
            showWindNor.text = PlayerPrefs.GetInt("WindNor").ToString();

        }
    }
    public void LoadWindBoss()
    {
        if (PlayerPrefs.HasKey("WindBoss"))
        {
            showWindBoss.text = PlayerPrefs.GetInt("WindBoss").ToString();
        }
    }
}
