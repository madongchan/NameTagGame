using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class totalWaterYJ : MonoBehaviour
{
    public Text totalWA;
    int totalSco;

    void Update()
    {
        totalSco = GameManager.instance.topWaterNor + GameManager.instance.topWaterBoss;
        totalWA.text = totalSco.ToString();
    }
}
