using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_GreenRotationPlatform : MonoBehaviour
{
    int rotationcheck = 0;
    bool isRotation = false;
    private void Update()
    {
        if (isRotation == true)
        {
            if (this.transform.eulerAngles.z == 0)
            {
                rotationcheck = 1;
                iTween.RotateTo(this.gameObject, new Vector3(0, 0, -180f), 1.0f);
            }
            else if (this.transform.eulerAngles.z == 180)
            {
                rotationcheck = 0;
                iTween.RotateTo(this.gameObject, new Vector3(0, 0, -360f), 1.0f);
                //this.transform.rotation = Quaternion.Euler(0, 0, 0);
            }
        }
        
    }
    public bool IsFlipZ()//뒤집힌 상태
    {
        return rotationcheck == 1;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Wind"))
        {
            StartCoroutine("DelayTimer");
            isRotation = true;
        }
    }
    IEnumerator DelayTimer()
    {
        yield return new WaitForSeconds(1.0f);
        isRotation = false;
    }
}
