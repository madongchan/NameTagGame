using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoToBossStage2YJ : MonoBehaviour
{
    private Animator anim;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }
    public BoxCollider2D col;
    public GoalOfAllYJ isGoal;//?°ñÀÎ Çß´Â°¡

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            anim.SetTrigger("goal");
            Invoke("timeDelay", 2.0f);
        }
    }


    void timeDelay()
    {
        isGoal.isGoal = true;
        isGoal.isWindNor = true;
        
        PlayerPrefs.SetInt("isWindGoal", System.Convert.ToInt16(GameManager.instance.isWindGoal));
        
    }
}
