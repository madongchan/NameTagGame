using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pickedHeartYJ : MonoBehaviour
{
    public GameObject pickedHeart;

    public AudioSource Audio;
    public AudioClip itemSound;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if(GameManager.instance.hp < 3)
            {
                ////무적 테이프 관련 코드.
                ////몇개을 먹든 충돌하면 ExtraHp가 0이 되기 때문에 따로 최댓값 설정 안함
                //if (GameManager.instance.ExtraHp != 0)
                //    GameManager.instance.ExtraHp = 0;
                //else
                GameManager.instance.hp = GameManager.instance.hp + 1;
            }

            pickedHeart.SetActive(false);
            Debug.Log("체력 추가 하트와 충돌함");

            Audio.clip = itemSound;
            Audio.Play();
        }
    }
}
