using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_BossWordSpawner : MonoBehaviour
{
    // 비활성화 시 Invoke Coroutine 정지
    void OnDisable()
    {
        //CancelInvoke();
        StopAllCoroutines();
    }

    public LJH_Stage4Boss boss;

    [Header("Word Prebab")]
    public GameObject[] wordPrabab1 = new GameObject[7]; // Clean
    public GameObject[] wordPrabab2 = new GameObject[8]; // Door
    public GameObject[] wordPrabab3 = new GameObject[10]; // First
    public GameObject[] wordPrabab4 = new GameObject[6]; // Hi
    public GameObject[] wordPrabab5 = new GameObject[9]; // Run
    public GameObject[] wordPrabab6 = new GameObject[7]; // Smoke

    // update 호출 제한
    [HideInInspector]
    public bool isOneTime = true;

    int i = 0;

    // 문장 Index
    int wordIndex = 0;

    public AudioSource Audio;
    public AudioClip spitSound;

    void Update()
    {
        if (wordIndex == 0)
        {
            if (isOneTime)
            {
                if (boss.isWordAttack)
                {
                    if (i >= wordPrabab3.Length) // 바로 전 단계의 문장 길이를 가지고 와야함
                    {
                        i = 0;
                    }

                    wordIndex = 1;
                    transform.position = new Vector2(transform.position.x, transform.position.y);
                    StartCoroutine("WordAttackDelay");
                    isOneTime = false;
                }
            }
        }

        if (wordIndex == 1)
        {
            if (isOneTime)
            {
                if (boss.isWordAttack)
                {
                    if (i >= wordPrabab1.Length) // 바로 전 단계의 문장 길이를 가지고 와야함
                    {
                        i = 0;
                    }

                    wordIndex = 2;
                    transform.position = new Vector2(transform.position.x, transform.position.y);
                    StartCoroutine("Word2AttackDelay");
                    isOneTime = false;
                }
            }
        }

        if (wordIndex == 2)
        {
            if (isOneTime)
            {
                if (boss.isWordAttack)
                {
                    if (i >= wordPrabab2.Length) // 바로 전 단계의 문장 길이를 가지고 와야함
                    {
                        i = 0;
                    }

                    wordIndex = 0;
                    transform.position = new Vector2(transform.position.x, transform.position.y);
                    StartCoroutine("Word3AttackDelay");
                    isOneTime = false;
                }
            }
        }
        if (wordIndex == 3)
        {
            if (isOneTime)
            {
                if (boss.isWordAttack)
                {
                    if (i >= wordPrabab3.Length) // 바로 전 단계의 문장 길이를 가지고 와야함
                    {
                        i = 0;
                    }

                    wordIndex = 0;
                    transform.position = new Vector2(transform.position.x, transform.position.y);
                    StartCoroutine("Word4AttackDelay");
                    isOneTime = false;
                }
            }
        }
        if (wordIndex == 4)
        {
            if (isOneTime)
            {
                if (boss.isWordAttack)
                {
                    if (i >= wordPrabab4.Length) // 바로 전 단계의 문장 길이를 가지고 와야함
                    {
                        i = 0;
                    }

                    wordIndex = 0;
                    transform.position = new Vector2(transform.position.x, transform.position.y);
                    StartCoroutine("Word5AttackDelay");
                    isOneTime = false;
                }
            }
        }
        if (wordIndex == 5)
        {
            if (isOneTime)
            {
                if (boss.isWordAttack)
                {
                    if (i >= wordPrabab5.Length) // 바로 전 단계의 문장 길이를 가지고 와야함
                    {
                        i = 0;
                    }

                    wordIndex = 0;
                    transform.position = new Vector2(transform.position.x, transform.position.y);
                    StartCoroutine("Word6AttackDelay");
                    isOneTime = false;
                }
            }
        }
    }

    IEnumerator WordAttackDelay()
    {
        while (i < wordPrabab1.Length)
        {
            Instantiate(wordPrabab1[i], transform.position, transform.rotation);
            Audio.clip = spitSound;
            Audio.Play();
            i++;
            if (i == wordPrabab1.Length)
            {
                Audio.Stop();
                boss.Attack1ToFollow();
                boss.isFollow = true;
            }
            yield return new WaitForSeconds(0.3f);
        }
    }
    IEnumerator Word2AttackDelay()
    {
        while (i < wordPrabab2.Length)
        {
            Instantiate(wordPrabab2[i], transform.position, transform.rotation);
            Audio.clip = spitSound;
            Audio.Play();
            i++;
            if (i == wordPrabab2.Length)
            {
                Audio.Stop();
                boss.Attack1ToFollow();
                boss.isFollow = true;
            }
            yield return new WaitForSeconds(0.3f);
        }
    }
    IEnumerator Word3AttackDelay()
    {
        while (i < wordPrabab3.Length)
        {
            Instantiate(wordPrabab3[i], transform.position, transform.rotation);
            Audio.clip = spitSound;
            Audio.Play();
            i++;
            if (i == wordPrabab3.Length)
            {
                Audio.Stop();
                boss.Attack1ToFollow();
                boss.isFollow = true;
            }
            yield return new WaitForSeconds(0.3f);
        }
    }
    IEnumerator Word4AttackDelay()
    {
        while (i < wordPrabab4.Length)
        {
            Instantiate(wordPrabab4[i], transform.position, transform.rotation);
            Audio.clip = spitSound;
            Audio.Play();
            i++;
            if (i == wordPrabab4.Length)
            {
                Audio.Stop();
                boss.Attack1ToFollow();
                boss.isFollow = true;
            }
            yield return new WaitForSeconds(0.3f);
        }
    }
    IEnumerator Word5AttackDelay()
    {
        while (i < wordPrabab5.Length)
        {
            Instantiate(wordPrabab5[i], transform.position, transform.rotation);
            Audio.clip = spitSound;
            Audio.Play();
            i++;
            if (i == wordPrabab5.Length)
            {
                Audio.Stop();
                boss.Attack1ToFollow();
                boss.isFollow = true;
            }
            yield return new WaitForSeconds(0.3f);
        }
    }
    IEnumerator Word6AttackDelay()
    {
        while (i < wordPrabab6.Length)
        {
            Instantiate(wordPrabab6[i], transform.position, transform.rotation);
            Audio.clip = spitSound;
            Audio.Play();
            i++;
            if (i == wordPrabab6.Length)
            {
                Audio.Stop();
                boss.Attack1ToFollow();
                boss.isFollow = true;
            }
            yield return new WaitForSeconds(0.3f);
        }
    }
}
