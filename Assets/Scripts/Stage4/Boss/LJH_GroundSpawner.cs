using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_GroundSpawner : MonoBehaviour
{
    // Stage4 Platform Spawner Script

    private GameObject Player;

    public GameObject GroundPrefab;
    public float Interval;

    private float Rand;

    private Vector2 playerVec;

    
    void Awake()
    {
        Player = GameObject.FindWithTag("Player");        
    }

    void Start()
    {
        // 플레이어 Vector Init
        playerVec = new Vector2(Player.transform.position.x, Player.transform.position.y);

        // 1번에 5개 플랫폼 생성
        RandGround(3);
        RandGround(6);
        RandGround(9);
        RandGround(12);
        RandGround(15);
    }
        
    void Update()
    {        
        transform.position = new Vector2(transform.position.x, Player.transform.position.y);

        if (transform.position.y - playerVec.y >= 14)
        {
            // 플레이어 Vector Init
            playerVec = new Vector2(Player.transform.position.x, Player.transform.position.y);

            Instantiate(GroundPrefab, new Vector3(transform.position.x + Random.Range(-7, 8), transform.position.y + 3, 1), transform.rotation);
            Instantiate(GroundPrefab, new Vector3(transform.position.x + Random.Range(-7, 8), transform.position.y + 6, 1), transform.rotation);
            Instantiate(GroundPrefab, new Vector3(transform.position.x + Random.Range(-7, 8), transform.position.y + 9, 1), transform.rotation);
            Instantiate(GroundPrefab, new Vector3(transform.position.x + Random.Range(-7, 8), transform.position.y + 12, 1), transform.rotation);
            Instantiate(GroundPrefab, new Vector3(transform.position.x + Random.Range(-7, 8), transform.position.y + 15, 1), transform.rotation);

        }
    }

    void RandGround(int Y)
    {
        // 위치 랜덤
        Rand = Random.Range(0, 3);

        if (Rand == 0)
            Instantiate(GroundPrefab, new Vector3(transform.position.x + 0, transform.position.y + Y,1), transform.rotation);
        else if (Rand == 1)
            Instantiate(GroundPrefab, new Vector3(transform.position.x + 7, transform.position.y + Y,1), transform.rotation);
        else if (Rand == 2)
            Instantiate(GroundPrefab, new Vector3(transform.position.x - 7, transform.position.y + Y,1), transform.rotation);
    }
}
