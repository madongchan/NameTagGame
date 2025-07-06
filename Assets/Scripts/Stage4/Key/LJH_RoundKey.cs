using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_RoundKey : MonoBehaviour
{
    [Header ("Key Group")]
    public GameObject RKey;
    public GameObject TKey;
    public GameObject SKey;

    public GameObject Paper;

    //public LJH_KeyGroup KeyGroup;
    public GameObject Lock;
    public bool isWind;

    bool isMove;

    public int index;

    public RoundLock R_Lock;
    public SquareLock S_Lock;
    public TriangleLock T_Lock;

    Vector3 initPos;

    void Awake()
    {
        //initPos = GetComponent<Transform>();
        initPos = transform.position;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // 바람불면 날아가고
        if (collision.gameObject.CompareTag("Wind") && !Paper.activeSelf)
        {
            isMove = true;
            isWind = true;
            R_Lock.noAnswer = false;
            S_Lock.noAnswer = false;
            T_Lock.noAnswer = false;
        }

        // 가위로 자르면 바뀜
        if(collision.gameObject.CompareTag("CutRange"))
        {
            index++;
            isWind = false;
        }

        
    }

    void Update()
    {
        if (isMove & !R_Lock.noAnswer & !S_Lock.noAnswer & !T_Lock.noAnswer) 
        {
            transform.position = Vector2.Lerp(new Vector2(transform.position.x, transform.position.y),
                                              new Vector2(Lock.transform.position.x, Lock.transform.position.y), Time.deltaTime * 2.5f);
        }
        else if (R_Lock.noAnswer || S_Lock.noAnswer || T_Lock.noAnswer)
        {
            
            transform.position = Vector2.Lerp(new Vector2(transform.position.x, transform.position.y),
                                              initPos, Time.deltaTime * 2.5f);

            isMove = false;
        }

        if (index == 3)
            index = 0;

        if (!isWind)
        {
            if (index == 0)
            {
                RKey.SetActive(true);
                SKey.SetActive(false);
                TKey.SetActive(false);
            }
            if (index == 1)
            {
                RKey.SetActive(false);
                SKey.SetActive(true);
                TKey.SetActive(false);
            }
            if (index == 2)
            {
                RKey.SetActive(false);
                SKey.SetActive(false);
                TKey.SetActive(true);
            }
        }


    }
}
