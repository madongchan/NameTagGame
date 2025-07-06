using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_ChalkSpawner : MonoBehaviour
{
    // 비활성화 시 Invoke Coroutine 정지
    void OnDisable()
    {
        //CancelInvoke();
        StopAllCoroutines();
    }

    public GameObject ChalkPrefab;
    public float interval;
    public GameObject player;
    public float randX;
    public int rand;
    public float randY;

    void Awake()
    {
        player = GameObject.FindWithTag("Player");
       
    }

    IEnumerator Start()
    {
        while (true)
        {
            randX = Random.Range(0, 2); // 0 1
            rand = Random.Range(0, 7);
            if (rand == 0)
            {
                randY = -2.5f;
            }
            else if (rand == 1)
            {
                randY = 2.3f;
            }
            else if (rand == 2)
            {
                randY = 5.5f;
            }
            else if (rand == 3)
            {
                randY = 10.0f;
            }
            else if (rand == 4)
            {
                randY = 13.8f;
            }
            else if (rand == 5)
            {
                randY = 18.3f;
            }
            else if (rand == 6)
            {
                randY = 21.8f;
            }

            if (randX == 0 ) // left -> right
            {
                Instantiate(ChalkPrefab, new Vector2(-transform.position.x, transform.position.y + randY), transform.rotation);
                yield return new WaitForSeconds(interval);
            }

            if (randX == 1) // right -> left
            {
                Instantiate(ChalkPrefab, new Vector2(transform.position.x, transform.position.y + randY), transform.rotation);
                yield return new WaitForSeconds(interval);
            }
            
        }
    }

}
