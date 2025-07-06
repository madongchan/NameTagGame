using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Locker : MonoBehaviour
{
    public RoundLock r_Lock;
    public TriangleLock t_Lock;
    public SquareLock s_Lock;


    public GameObject lockerB;
    public GameObject Lock;

    public BoxCollider2D lockerCol;

    public Animator anim;

    // Update is called once per frame
    void Update()
    {
        if (r_Lock.isOpen || t_Lock.isOpen || s_Lock.isOpen)
        {
            // 
            Lock.SetActive(false);
            anim.SetTrigger("isOpen");

            Invoke("lockerB_Open", 0.32f);

        }
    }

    void lockerB_Open()
    {
        lockerCol.enabled = false;
        lockerB.SetActive(true);
    }
}
