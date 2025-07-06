using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_PlugSpawner : MonoBehaviour
{
    // 비활성화 시 Invoke Coroutine 정지
    void OnDisable()
    {
        CancelInvoke();
        StopAllCoroutines();
    }
    public GameObject PlugPrefab;
    public float interval;
    private float Rand;

    IEnumerator SpawnPlug()
    {
        while (true)
        {
            if (Rand == 0)
                Instantiate(PlugPrefab, new Vector2(transform.position.x + 8, transform.position.y), transform.rotation);
            else if (Rand == 1)
                Instantiate(PlugPrefab, new Vector2(transform.position.x - 8, transform.position.y), transform.rotation);
            yield return new WaitForSeconds(interval);
        }
    }

    void Spawn()
    {
        StartCoroutine("SpawnPlug");
    }

    void Awake()
    {
        Invoke("Spawn", 10.0f);
    }

    // Update is called once per frame
    void Update()
    {
        Rand = Random.Range(0, 2); // 0~1
        transform.position = new Vector3(Camera.main.transform.position.x, Camera.main.transform.position.y+10.0f, 0.0f);
    }
}
