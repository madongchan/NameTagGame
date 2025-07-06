using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movingCamYJ : MonoBehaviour
{
    public GameObject followObj;
    Transform objTrans;

    private void Start()
    {
        objTrans = followObj.transform;
    }
    private void LateUpdate()
    {
        transform.position = 
            new Vector3(objTrans.position.x, objTrans.position.y, -1);
    }
}
