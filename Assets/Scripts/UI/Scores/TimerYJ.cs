using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TimerYJ : MonoBehaviour
{
    public float limitTime;
    public Text timeT;

    public GameObject timeOverP;
    public pauseTimeYJ pause; // 게임 오버 화면 나오면 플레이어 움직이지 못하게
    //public LJH_GoToBossStage goBoss1; //골인 했는지 판단
    public GoalOfAllYJ isGoal;

    private void Update()
    {
        limitTime -= Time.deltaTime;
        timeT.text = "남은 시간 : " + Mathf.Round(limitTime) + " ";

        if (limitTime < 0) //타임 오버 시 정지
        {
            limitTime = 0;
            timeOverP.SetActive(true);
            pause.Pause(); //resume은 클릭할 때 하도록 함.
        }

        if(isGoal.isGoal) //골인 후 점수판 내려올 시 정지
        {
            pause.Pause();
        }
    }
}
