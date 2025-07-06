using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoalOfAllYJ : MonoBehaviour
{
    // 일반, 보스 스테이지 점수 차등
    public bool isGoal = false;
    public bool isBossGoal = false;

    public bool isWaNor = false;
    public bool isWaBoss = false;
    
    public bool isWindNor = false;
    public bool isWindBoss = false;

    public bool isColNor = false;
    public bool isColBoss = false;

    public bool isSciNor = false;
    public bool isSciBoss = false;

    public void Start()
    {
        isGoal = false;
        isBossGoal = false;

        isWaNor = false;
        isWaBoss = false;

        isWindNor = false;
        isWindBoss = false;

        isColNor = false;
        isColBoss = false;

        isSciNor = false;
        isSciBoss = false;
    }
}
