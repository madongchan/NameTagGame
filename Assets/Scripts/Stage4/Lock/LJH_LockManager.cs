using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LJH_LockManager : MonoBehaviour
{
    int randValue;

    public GameObject R_Key;
    public GameObject S_Key;
    public GameObject T_Key;

    void Awake()
    {
        randValue = Random.Range(0, 3);
    }
    void Start()
    {
        if (randValue == 0)
        {
            R_Key.SetActive(true);
            S_Key.SetActive(false);
            T_Key.SetActive(false);
        }
        else if (randValue == 1)
        {
            R_Key.SetActive(false);
            S_Key.SetActive(true);
            T_Key.SetActive(false);
        }
        else if (randValue == 2)
        {
            R_Key.SetActive(false);
            S_Key.SetActive(false);
            T_Key.SetActive(true);
        }
    }
}
