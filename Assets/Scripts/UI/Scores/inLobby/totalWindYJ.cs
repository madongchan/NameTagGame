using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class totalWindYJ : MonoBehaviour
{
    public Text totalWi;
    int totalSco;

    void Update()
    {
        totalSco = GameManager.instance.topWindNor + GameManager.instance.topWindBoss;
        totalWi.text = totalSco.ToString();
    }
}
