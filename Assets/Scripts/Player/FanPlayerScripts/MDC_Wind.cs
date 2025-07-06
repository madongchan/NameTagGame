using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_Wind : MonoBehaviour
{
    private Animator anim;
    private BoxCollider2D boxCollider;
    private void Awake()
    {
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
    }
    public void OnActiveWind()
    {
        gameObject.SetActive(true);
        boxCollider.enabled = true;
        
    }
    private void OffActiveWind()
    {
        boxCollider.enabled = false;
        gameObject.SetActive(false);
    }
}
