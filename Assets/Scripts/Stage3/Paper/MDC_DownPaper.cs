using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_DownPaper : MonoBehaviour
{
    void Update()
    {
        transform.Translate(Vector3.down * Time.deltaTime * 4);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("glueweb"))
        {
            Destroy(this.gameObject, 0.2f);
        }
    }
}
