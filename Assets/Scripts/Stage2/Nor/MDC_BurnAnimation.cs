using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_BurnAnimation : MonoBehaviour
{
    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = player.position;
    }
}
