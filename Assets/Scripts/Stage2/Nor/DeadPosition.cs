using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeadPosition : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            GameManager.instance.hp = 0;
        }
    }
}
