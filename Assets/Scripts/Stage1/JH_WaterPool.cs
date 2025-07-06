using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class JH_WaterPool : MonoBehaviour
{    
    public MDC_WaterGunPlayerMove player1;
    public MDC_FanPlayerMove player2;
    public MDC_ColorPlayerMove player3;
    public MDC_ScissorsPlayerMove player4;
    float originalPlayerSpeed;

    void Start()
    {
        if (SceneManager.GetActiveScene().name == "bos_Stage4")
            Destroy(gameObject, 30.0f);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            if (collision.gameObject.name == "WaterPlayer")
            {
                player1 = GameObject.Find("WaterPlayer").GetComponent<MDC_WaterGunPlayerMove>();

                originalPlayerSpeed = player1.speed;
                player1.speed = player1.speed * 0.5f; // 50�� �ӵ� ����        
            }
            else if (collision.gameObject.name == "FanPlayerPrefab")
            {
                player2 = GameObject.Find("FanPlayerPrefab").GetComponent<MDC_FanPlayerMove>();

                originalPlayerSpeed = player2.speed;
                player2.speed = player2.speed * 0.5f; // 50�� �ӵ� ����            

            }
            else if (collision.gameObject.name == "ColorPlayerPrefab")
            {
                player3 = GameObject.Find("ColorPlayerPrefab").GetComponent<MDC_ColorPlayerMove>();

                originalPlayerSpeed = player3.speed;
                player3.speed = player3.speed * 0.5f; // 50�� �ӵ� ����          

            }
            else if (collision.gameObject.name == "ScissorsPlayerPrefab")
            {
                player4 = GameObject.Find("ScissorsPlayerPrefab").GetComponent<MDC_ScissorsPlayerMove>();

                originalPlayerSpeed = player4.speed;
                player4.speed = player4.speed * 0.5f; // 50�� �ӵ� ����          
            }
      
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (collision.gameObject.name == "WaterPlayer")
            {
                player1 = GameObject.Find("WaterPlayer").GetComponent<MDC_WaterGunPlayerMove>();

                player1.speed = originalPlayerSpeed; // �����·�  
            }
            else if (collision.gameObject.name == "FanPlayerPrefab")
            {
                player2 = GameObject.Find("FanPlayerPrefab").GetComponent<MDC_FanPlayerMove>();

                player2.speed = originalPlayerSpeed; // �����·�             

            }
            else if (collision.gameObject.name == "ColorPlayerPrefab")
            {
                player3 = GameObject.Find("ColorPlayerPrefab").GetComponent<MDC_ColorPlayerMove>();

                player3.speed = originalPlayerSpeed; // �����·�       

            }
            else if (collision.gameObject.name == "ScissorsPlayerPrefab")
            {
                player4 = GameObject.Find("ScissorsPlayerPrefab").GetComponent<MDC_ScissorsPlayerMove>();

                player4.speed = originalPlayerSpeed; // �����·�        
            }

            Destroy(gameObject);
        }
    }
}
