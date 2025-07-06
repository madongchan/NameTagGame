using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movingScoreBoardYJ : MonoBehaviour
{
    public GameObject targetPosition;
    //public LJH_GoToBossStage goBoss1; //골인 했는지 판단
    public GoalOfAllYJ isGoal;
    Animator anim;
    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (isGoal.isGoal)
        {
            anim.SetTrigger("isGoal");
        }
    }
}
