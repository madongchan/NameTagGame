using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class totalColorYJ : MonoBehaviour
{
    public Text totalCo;
    int totalSco;

    void Update()
    {
        totalSco = GameManager.instance.topColorNor + GameManager.instance.topColorBoss;
        totalCo.text = totalSco.ToString();
    }
}
