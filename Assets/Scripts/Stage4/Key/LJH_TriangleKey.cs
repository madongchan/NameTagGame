using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_TriangleKey : MonoBehaviour
{
    public GameObject RKey;    
    public GameObject SKey;

    public LJH_KeyGroup KeyGroup;
    public GameObject Lock;

    bool isMove;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("FireBall"))
        {
            isMove = true;
            RKey.SetActive(false);
            SKey.SetActive(false);
        }
    }

    void Update()
    {
        if (isMove)
        {
            transform.position = Vector2.Lerp(new Vector2(transform.position.x, transform.position.y),
                                              new Vector2(Lock.transform.position.x, Lock.transform.position.y), Time.deltaTime * 2.5f);
        }
    }
}
