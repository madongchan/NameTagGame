using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_TrashSpawner : MonoBehaviour
{
    // 비활성화 시 Invoke Coroutine 정지
    void OnDisable()
    {
        //CancelInvoke();
        StopAllCoroutines();
    }

    public GameObject TrashPrefab;
    public float interval;

    public AudioClip pop;
    public AudioSource Audio;

    IEnumerator Start()
    {
        while (true)
        {
            Audio.clip = pop;
            Audio.Play();

            Instantiate(TrashPrefab, new Vector2(transform.position.x, transform.position.y), transform.rotation);
            yield return new WaitForSeconds(interval);
        }
    }

}

