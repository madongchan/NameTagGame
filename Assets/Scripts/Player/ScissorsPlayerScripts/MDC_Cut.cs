using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_Cut : MonoBehaviour
{
    private BoxCollider2D boxCollider;
    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        //여기에 가위 장애물 상호작용 작성하면 됨
    }
    public void OnActiveCut()
    {
        gameObject.SetActive(true);
        boxCollider.enabled = true;
    }
    public void OffActiveCut()
    {
        boxCollider.enabled = false;
        gameObject.SetActive(false);
    }
}
