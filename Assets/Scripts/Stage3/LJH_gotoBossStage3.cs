using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LJH_gotoBossStage3 : MonoBehaviour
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
            Invoke("timeDelay", 1.0f);
        }

    }


    void timeDelay()
    {
        isGoal.isGoal = true;
        isGoal.isColNor = true; 
        PlayerPrefs.SetInt("isColorNorGoal", System.Convert.ToInt16(GameManager.instance.isColorGoal));
        
    }
}
