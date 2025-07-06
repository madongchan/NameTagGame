using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_Dust : MonoBehaviour
{
    public GameObject Road;
    public Transform Dust;
    public Transform player;
    public bool chase;
    public JH_FlyBugMove move;
    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            Road.SetActive(false);
            chase = true;
            move.enabled = false;            
        }
    }
}
