using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class LJH_GoToBossStage : MonoBehaviour
{
    private Animator anim;

    public GoalOfAllYJ isGoal;//?골인 했는가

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
        isGoal.isWaNor = true;
        //GameManager.instance.isWaterGoal = true;
        // 스킬 해금 위해 bool값 저장.
        PlayerPrefs.SetInt("isWaterGoal", System.Convert.ToInt16(GameManager.instance.isWaterGoal));
        
    }
}
