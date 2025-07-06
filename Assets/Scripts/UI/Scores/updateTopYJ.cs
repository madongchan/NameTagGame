using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class updateTopYJ : MonoBehaviour
{
    public GoalOfAllYJ isGoal;
    public showScoreYJ scorePanel;

    //playerPrefs를 사용하기 위한 변수들
    public Text topScore;

    private void Update()
    {
        if (isGoal.isGoal)
        {
            //물 스테이지
            if (isGoal.isWaNor && GameManager.instance.topWaterNor < scorePanel.total)
            {
                SaveWaterNor();
                GameManager.instance.topWaterNor = scorePanel.total;
                Debug.Log("최고 점수 갱신");
            }
            if (isGoal.isWaBoss && GameManager.instance.topWaterBoss < scorePanel.total)
            {
                SaveWaterBoss();
                GameManager.instance.topWaterBoss = scorePanel.total;
                Debug.Log("최고 점수 갱신");
            }
            //바람 스테이지
            if (isGoal.isWindNor && GameManager.instance.topWindNor < scorePanel.total)
            {
                SaveWindNor();
                GameManager.instance.topWindNor = scorePanel.total;
                Debug.Log("최고 점수 갱신");
            }
            if (isGoal.isWindBoss && GameManager.instance.topWindBoss < scorePanel.total)
            {
                SaveWindBoss();
                GameManager.instance.topWindBoss = scorePanel.total;
                Debug.Log("최고 점수 갱신");
            }
            //색칠 스테이지
            if (isGoal.isColNor && GameManager.instance.topColorNor < scorePanel.total)
            {
                SaveColorNor();
                GameManager.instance.topColorNor = scorePanel.total;
                Debug.Log("최고 점수 갱신");
            }
            if (isGoal.isColBoss && GameManager.instance.topColorBoss < scorePanel.total)
            {
                SaveColorBoss();
                GameManager.instance.topColorBoss = scorePanel.total;
                Debug.Log("최고 점수 갱신");
            }
            //가위 스테이지
            if (isGoal.isSciNor && GameManager.instance.topClassNor < scorePanel.total)
            {
                SaveScissorNor();
                GameManager.instance.topClassNor = scorePanel.total;
                Debug.Log("최고 점수 갱신");
            }
            if (isGoal.isSciBoss && GameManager.instance.topClassBoss < scorePanel.total)
            {
                SaveScissorBoss();
                GameManager.instance.topClassBoss = scorePanel.total;
                Debug.Log("최고 점수 갱신");
            }
        }
    }

    public void SaveWaterNor()
    {
        PlayerPrefs.SetInt("WaterNor", int.Parse(topScore.text));
    }
    public void SaveWaterBoss()
    {
        PlayerPrefs.SetInt("WaterBoss", int.Parse(topScore.text));
    }
    public void SaveWindNor()
    {
        PlayerPrefs.SetInt("WindNor", int.Parse(topScore.text));
    }
    public void SaveWindBoss()
    {
        PlayerPrefs.SetInt("WindBoss", int.Parse(topScore.text));
    }
    public void SaveColorNor()
    {
        PlayerPrefs.SetInt("ColorNor", int.Parse(topScore.text));
    }
    public void SaveColorBoss()
    {
        PlayerPrefs.SetInt("ColorBoss", int.Parse(topScore.text));
    }
    public void SaveScissorNor()
    {
        PlayerPrefs.SetInt("ScissorNor", int.Parse(topScore.text));
    }
    public void SaveScissorBoss()
    {
        PlayerPrefs.SetInt("ScissorBoss", int.Parse(topScore.text));
    }

}
