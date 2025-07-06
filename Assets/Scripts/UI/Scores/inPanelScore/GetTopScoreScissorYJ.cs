using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GetTopScoreScissorYJ : MonoBehaviour
{
    public Text showScissorNor;
    public Text showScissorBoss;
    bool isScissorBoss = false;


    private void Update()
    {
        LoadScissorNor();
        isScissorBoss = System.Convert.ToBoolean(PlayerPrefs.GetInt("isScissorBossGoal"));
        if (isScissorBoss)
        {
            LoadScissorBoss();
        }
    }
    public void LoadScissorNor()
    {
        if (PlayerPrefs.HasKey("ScissorNor"))
        {
            showScissorNor.text = PlayerPrefs.GetInt("ScissorNor").ToString();

        }
    }
    public void LoadScissorBoss()
    {
        if (PlayerPrefs.HasKey("ScissorBoss"))
        {
            showScissorBoss.text = PlayerPrefs.GetInt("ScissorBoss").ToString();
        }
    }
}
