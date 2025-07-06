using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_SwampFloorMove : MonoBehaviour
{
    private void Update()
    {
        if (this.transform.localPosition.y <= 0.5f)
        {
            if (GameManager.instance.isEqualColor == true)
            {
                this.transform.localPosition =
                new Vector3(this.gameObject.transform.localPosition.x,

                 this.gameObject.transform.localPosition.y + (Time.deltaTime * 5f)//!

                 , this.gameObject.transform.localPosition.z);
            }
        }
    }
    private void OnCollisionStay2D(Collision2D other)
    {
        if (other.collider.gameObject.CompareTag("Player"))
        {
            this.transform.localPosition =
            new Vector3(this.gameObject.transform.localPosition.x,

             this.gameObject.transform.localPosition.y - Time.deltaTime//!

             , this.gameObject.transform.localPosition.z);
        }
    }
}
