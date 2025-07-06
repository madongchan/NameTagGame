using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShowTopScoreYJ : MonoBehaviour
{
    public Text WaNor;
    public Text WaBoss;

    private void Start()
    {
        WaNor.text = GameManager.instance.topWaterNor.ToString();
    }
    private void Update()
    {
        WaNor.text = GameManager.instance.topWaterNor.ToString();

        if(GameManager.instance.isWaterGoal)
        {
            WaBoss.text = GameManager.instance.topWaterBoss.ToString();
        }
    }
}
