using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_Stage4WaveSpawner : MonoBehaviour
{

    // 비활성화 시 Invoke Coroutine 정지
    void OnDisable()
    {
        //CancelInvoke();
        StopAllCoroutines();
    }

    public LJH_Stage4BossWave Boss;
    public LJH_tailHitArea tailHit;

    [Header ("ColorWaves")]
    public GameObject redWavePrafab;
    public GameObject blueWavePrafab;
    public GameObject greenWavePrafab;

    [Header ("Spawn Interval")]
    public float interval;

    [HideInInspector]
    public float rand;

    // update에서 한번만 호출되게하는 Bool값
    [HideInInspector]
    public bool oneTime = false;
    [HideInInspector]
    public bool oneTime1 = false;

    public AudioSource Audio;
    public AudioClip waveClip;

    public int count;

    void Update()
    {
        if (tailHit.HpSlider.value <= 0)
        {
            // Invoke,Coroutine 멈춰서 버그 방지
            CancelInvoke();
            StopAllCoroutines();
        }
        if (Boss.attackTime == true && !oneTime)
        {
            count = 0;
            StartCoroutine("Attack");
            oneTime = true;
        }            
        if (Boss.attackTime == false && !oneTime1)
        {
            StopCoroutine("Attack");
            oneTime1 = true;
        }
            
    }

    IEnumerator Attack()
    {
        while (true)
        {
            rand = Random.Range(0, 3); // 0 1 2
            
            if (rand == 0) 
            {
                Audio.clip = waveClip;
                Audio.Play();

                Instantiate(redWavePrafab, new Vector2(transform.position.x, transform.position.y), transform.rotation);
                yield return new WaitForSeconds(interval);
            }

            if (rand == 1) 
            {
                Audio.clip = waveClip;
                Audio.Play();

                Instantiate(blueWavePrafab, new Vector2(transform.position.x, transform.position.y), transform.rotation);
                yield return new WaitForSeconds(interval);
            }

            if (rand == 2)
            {
                Audio.clip = waveClip;
                Audio.Play();

                Instantiate(greenWavePrafab, new Vector2(transform.position.x, transform.position.y), transform.rotation);
                yield return new WaitForSeconds(interval);
            }

            count++;
        }
    }
}
