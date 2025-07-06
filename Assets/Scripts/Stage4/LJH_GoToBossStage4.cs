using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LJH_GoToBossStage4 : MonoBehaviour
{
    private Animator anim;

    public GoalOfAllYJ isGoal;//?°ñÀÎ Çß´Â°¡

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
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
        isGoal.isSciNor = true;
        PlayerPrefs.SetInt("isScissorGoal", System.Convert.ToInt16(GameManager.instance.isClassGoal));
        
    }
}
