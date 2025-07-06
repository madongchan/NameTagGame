using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class totalScissorYJ : MonoBehaviour
{
    public Text totalSi;
    int totalSco;

    void Update()
    {
        totalSco = GameManager.instance.topClassNor + GameManager.instance.topClassBoss;
        totalSi.text = totalSco.ToString();
    }
}
