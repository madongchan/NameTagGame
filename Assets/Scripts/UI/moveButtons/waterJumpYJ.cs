using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class waterJumpYJ : MonoBehaviour
{
    GameObject PlayerWater;
    MDC_WaterGunPlayerMove WaterGunScript;

    void Start()
    {
        PlayerWater = GameObject.Find("WaterPlayer");
        WaterGunScript = PlayerWater.GetComponent<MDC_WaterGunPlayerMove>();
    }
    public void WaterJumpBtn()
    {
        //WaterGunScript.jumpBtn = true;
        Debug.Log("water jump btn click");
    }
}
