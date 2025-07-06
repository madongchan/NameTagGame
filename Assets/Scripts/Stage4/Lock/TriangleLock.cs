using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriangleLock : MonoBehaviour
{
    // 비활성화 시 Invoke Coroutine 정지
    void OnDisable()
    {
        CancelInvoke();
        //StopAllCoroutines();
    }
    public SpriteRenderer sprRen;
    public Sprite Open;

    public AudioSource Audio;
    public AudioClip lockSound;

    public bool isOpen = false;

    public bool noAnswer=false;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("TriangleKey"))
        {
            Invoke("OpenKey", 1.0f);
            Destroy(collision.gameObject, 1.0f);
        }
        else if (collision.gameObject.CompareTag("TriangleKey") || collision.gameObject.CompareTag("SquareKey"))
            noAnswer = true;
    }

    void OpenKey()
    {
        isOpen = true;
        Audio.clip = lockSound;
        Audio.Play();

        sprRen.sprite = Open;
    }
}
