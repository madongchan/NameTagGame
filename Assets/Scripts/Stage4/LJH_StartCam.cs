using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_StartCam : MonoBehaviour
{
    public Camera StartCam;
    public Camera MainCam;

    public GameObject GStartCam;

    // Start is called before the first frame update
    void Start()
    {
        StartCam.enabled = true;
        MainCam.enabled = false;
        Invoke("ToggleCam", 5.5f);
    }

    // Update is called once per frame
    void Update()
    {
        if (StartCam.enabled)
            GStartCam.transform.Translate(0, 30.0f * Time.deltaTime, 0);
    }
    void ToggleCam()
    {
        StartCam.enabled = false;
        MainCam.enabled = true;
    }
}
