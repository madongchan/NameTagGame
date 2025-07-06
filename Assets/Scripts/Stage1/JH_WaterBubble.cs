using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class JH_WaterBubble : MonoBehaviour
{
    public MDC_WaterGunPlayerMove player1;
    public MDC_FanPlayerMove player2;
    public MDC_ColorPlayerMove player3;
    public MDC_ScissorsPlayerMove player4;

    public AudioSource Audio;
    public AudioClip slideSound;

    void Start()
    {
        if (SceneManager.GetActiveScene().name == "bos_Stage4" || SceneManager.GetActiveScene().name == "bos_Stage1")
        {
            Audio = GameObject.Find("SFx").GetComponent<AudioSource>();
            Destroy(gameObject, 30.0f);
        }
            
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (collision.gameObject.name == "WaterPlayer")
            {
                player1 = GameObject.Find("WaterPlayer").GetComponent<MDC_WaterGunPlayerMove>();
            }
            else if (collision.gameObject.name == "FanPlayerPrefab")
            {
                player2 = GameObject.Find("FanPlayerPrefab").GetComponent<MDC_FanPlayerMove>();

            }
            else if (collision.gameObject.name == "ColorPlayerPrefab")
            {
                player3 = GameObject.Find("ColorPlayerPrefab").GetComponent<MDC_ColorPlayerMove>();
            }
            else if (collision.gameObject.name == "ScissorsPlayerPrefab")
            {
                player4 = GameObject.Find("ScissorsPlayerPrefab").GetComponent<MDC_ScissorsPlayerMove>();

            }
        }
    }
    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Audio.clip = slideSound;
            Audio.Play();

            if (collision.gameObject.name == "WaterPlayer")
            {
                player1 = GameObject.Find("WaterPlayer").GetComponent<MDC_WaterGunPlayerMove>();

                if (player1.horizontalInput == 1 || GameManager.instance.isRightBtn == true)
                    player1.transform.Translate(new Vector2(1.0f, 0.0f));
                else if (player1.horizontalInput == -1 || GameManager.instance.isLeftBtn == true)
                    player1.transform.Translate(new Vector2(-1.0f, 0.0f));

            }
            else if (collision.gameObject.name == "FanPlayerPrefab")
            {
                player2 = GameObject.Find("FanPlayerPrefab").GetComponent<MDC_FanPlayerMove>();

                if (player2.horizontalInput == 1 || GameManager.instance.isRightBtn == true)
                    player2.transform.Translate(new Vector2(1.0f, 0.0f));
                else if (player2.horizontalInput == -1 || GameManager.instance.isLeftBtn == true)
                    player2.transform.Translate(new Vector2(-1.0f, 0.0f));

            }
            else if (collision.gameObject.name == "ColorPlayerPrefab")
            {
                player3 = GameObject.Find("ColorPlayerPrefab").GetComponent<MDC_ColorPlayerMove>();

                if (player3.horizontalInput == 1 || GameManager.instance.isRightBtn == true)
                    player3.transform.Translate(new Vector2(1.0f, 0.0f));
                else if (player3.horizontalInput == -1 || GameManager.instance.isLeftBtn == true)
                    player3.transform.Translate(new Vector2(-1.0f, 0.0f));

            }
            else if (collision.gameObject.name == "ScissorsPlayerPrefab")
            {
                player4 = GameObject.Find("ScissorsPlayerPrefab").GetComponent<MDC_ScissorsPlayerMove>();

                if (player4.horizontalInput == 1 || GameManager.instance.isRightBtn == true)
                    player4.transform.Translate(new Vector2(1.0f, 0.0f));
                else if (player4.horizontalInput == -1 || GameManager.instance.isLeftBtn == true)
                    player4.transform.Translate(new Vector2(-1.0f, 0.0f));
            }

        }
    }
}
