using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fanJumpYJ : MonoBehaviour
{
    GameObject PlayerFan;
    MDC_FanPlayerMove FanScript;

    public void Start()
    {
        PlayerFan = GameObject.Find("FanPlayerPrefab");
        FanScript = PlayerFan.GetComponent<MDC_FanPlayerMove>();
    }
    public void FanJumpBtn()
    {
        //FanScript.jumpBtn = true;
        Debug.Log("fan jump btn click");
    }
}
