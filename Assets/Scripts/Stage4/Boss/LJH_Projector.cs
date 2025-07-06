using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_Projector : MonoBehaviour
{
    public Vector3 ScreenCenter;

    // Start is called before the first frame update
    void Start()
    {
        //ScreenCenter = new Vector3(Camera.main.pixelWidth / 2, Camera.main.pixelHeight / 2);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(0, Camera.main.transform.position.y,1.5f);
    }
}
