using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LJH_Stage4Ground : MonoBehaviour
{
    public GameObject bubble;
    public GameObject pool;

    private int spawnRand;
    private int spawnRand2;
    private int randXPos;
    private int randXPos2;

    GameObject G_Bubble;
    GameObject G_Pool;

    void Awake()
    {
        if (SceneManager.GetActiveScene().name == "bos_Stage4")
        {
            spawnRand = Random.Range(0, 10); // 10%
            randXPos = Random.Range(-3, 4);
        }
        else if (SceneManager.GetActiveScene().name == "bos_Stage1")
        {
            spawnRand = Random.Range(0, 3); // 66.6%
            spawnRand2 = Random.Range(0, 3); // 66.6%

            randXPos = Random.Range(-2, 2);
            randXPos2 = Random.Range(-2, 2);
        }
    }

    void Start()
    {
        
            
        if (SceneManager.GetActiveScene().name == "bos_Stage4")
        {
            if (spawnRand == 0)
            {
                G_Bubble = Instantiate(bubble, new Vector3(transform.position.x + randXPos, transform.position.y + 0.8f, -0.5f), transform.rotation) as GameObject;
                G_Bubble.transform.parent = this.gameObject.transform;
            }

            //if (spawnRand == 1)
            //{
            //    G_Pool = Instantiate(pool, new Vector3(transform.position.x + randXPos, transform.position.y + 0.35f, -0.5f), transform.rotation) as GameObject;
            //    G_Pool.transform.parent = this.gameObject.transform;
            //}

            //Destroy(gameObject, 30.0f);
        }
            
        else if (SceneManager.GetActiveScene().name == "bos_Stage1")
        {
            if (spawnRand == 0)
            {
                G_Bubble = Instantiate(bubble, new Vector3(transform.position.x + randXPos, transform.position.y + 0.8f, -0.5f), transform.rotation) as GameObject;
                G_Bubble.transform.parent = this.gameObject.transform;
            }

            if (spawnRand2 == 1)
            {
                G_Pool = Instantiate(pool, new Vector3(transform.position.x + randXPos2, transform.position.y + 0.35f, -0.5f), transform.rotation) as GameObject;
                G_Pool.transform.parent = this.gameObject.transform;
            }

            Invoke("Spawn", 10.0f);
        }
    }

    void Update()
    {
        // 카메라 하단에 숨겨질 경우에 자동 삭제
        Vector3 view = Camera.main.WorldToScreenPoint(transform.position);
        if (view.y < -50 && SceneManager.GetActiveScene().name != "bos_Stage1")
        {
            Destroy(gameObject);    //스크린 좌표가 -50 이하일시 삭제          
        }
    }

    void Spawn()
    {
        Destroy(G_Bubble);
        Destroy(G_Pool);

        spawnRand = Random.Range(0, 3); // 66.6%
        randXPos = Random.Range(-2, 2);

        if (spawnRand == 0)
        {
            G_Bubble = Instantiate(bubble, new Vector3(transform.position.x + randXPos, transform.position.y + 0.8f, -0.5f), transform.rotation) as GameObject;
            G_Bubble.transform.parent = this.gameObject.transform;
        }

        if (spawnRand2 == 1)
        {
            G_Pool = Instantiate(pool, new Vector3(transform.position.x + randXPos2, transform.position.y + 0.35f, -0.5f), transform.rotation) as GameObject;
            G_Pool.transform.parent = this.gameObject.transform;
        }

        Invoke("Spawn", 10.0f); // recursion
    }
}
