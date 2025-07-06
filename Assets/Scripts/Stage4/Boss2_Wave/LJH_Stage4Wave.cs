using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_Stage4Wave : MonoBehaviour
{
    // 초음파 오브젝트 스크립트

    // 초음파 속도, 크기
    public float speed;
    public float size;
    
    float deathTime;
    float randomPos;
    int count;
    void Awake()
    {
        // BossManager에서 랜덤 공격(좌,우) 관리한 값을 가져옴
        randomPos = GameObject.Find("BossGroup").GetComponent<LJH_Stage4Boss2Manager>().wave_RandomPos;

        count = GameObject.Find("waveSpawner").GetComponent<LJH_Stage4WaveSpawner>().count;
        
        // Init
        deathTime = 3.0f;
        speed = 2.5f;
        size = 1.15f;

        Destroy(gameObject, deathTime);   
    }

    void Start()
    {
        if (count == 2 || count == 5 || count == 8)
        {
            if (randomPos == 0)
                randomPos = 1;
            else if (randomPos == 1)
                randomPos = 0;
        }

        if (randomPos == 0) // 좌
        {
            // Sprite Flip
            this.transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (randomPos == 1)
        {
            this.transform.localScale = new Vector3(1, 1, 1);
        }
    }

    void Update()
    {
        if(randomPos == 0) // 좌
        {          
            transform.Translate(speed * Time.deltaTime, -speed * Time.deltaTime, 0); // 초음파 MOVE
            this.transform.localScale += new Vector3(-size * Time.deltaTime, size * Time.deltaTime, 0); // 초음파 size 값으로 커지는 정도
        }
        else if(randomPos == 1) // 우
        {
            transform.Translate(-speed * Time.deltaTime, -speed * Time.deltaTime, 0);
            this.transform.localScale += new Vector3(size * Time.deltaTime, size * Time.deltaTime, 0);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            {            
            // 초음파 이름별로 색칠 스킬 스크립트 가져와서 관리
            if (this.name == "BlueWave(Clone)" && GameObject.Find("PlayerMod").transform.Find("ColorPlayerPrefab").gameObject.activeSelf == true) // Blue
            {
                if (GameObject.Find("ColorPlayerPrefab").GetComponent<MDC_ColorChage>().colorTurnNum == 3) // Blue
                {
                    Debug.Log("BLUE 색칠 성공");
                    this.gameObject.layer = 0;
                }
                else
                {
                    Debug.Log("BLUE 색칠 실패");
                    this.gameObject.layer = 10;
                }
            }
            else if (this.name == "GreenWave(Clone)" && GameObject.Find("PlayerMod").transform.Find("ColorPlayerPrefab").gameObject.activeSelf == true) // Green
            {
                if (GameObject.Find("ColorPlayerPrefab").GetComponent<MDC_ColorChage>().colorTurnNum == 2) // Green
                {
                    Debug.Log("GREEN 색칠 성공");
                    this.gameObject.layer = 0;
                }
                else
                {
                    Debug.Log("GREEN 색칠 실패");
                    this.gameObject.layer = 10;
                }
            }
            else if (this.name == "RedWave(Clone)" && GameObject.Find("PlayerMod").transform.Find("ColorPlayerPrefab").gameObject.activeSelf == true) // Red
            {
                // 색칠 스킬이 아닌상태에서도 기본값이 1이라서 해당되는 것 처리해야함
                if (GameObject.Find("ColorPlayerPrefab").GetComponent<MDC_ColorChage>().colorTurnNum == 1) // Red
                {
                    Debug.Log("RED 색칠 성공");
                    this.gameObject.layer = 0;
                }
                else
                {
                    Debug.Log("RED 색칠 실패");
                    this.gameObject.layer = 10;
                }
            }
            else
            {
                Debug.Log("색칠 스킬 실패");
                this.gameObject.layer = 10;
            }

        }
    }
}
