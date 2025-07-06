using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HurMove : MonoBehaviour
{
    public GameObject WaterPrefab;


    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }


    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("FireBall"))
        {
            Instantiate(WaterPrefab, transform.position + Vector3.left, transform.rotation);
        }
    }
}
