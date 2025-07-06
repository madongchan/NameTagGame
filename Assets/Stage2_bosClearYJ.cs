using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Stage2_bosClearYJ : MonoBehaviour
{
    Slider HpSlider;
    GameObject SliderFillArea;

    private void Awake()
    {
        SliderFillArea = GameObject.Find("Fill Area");
        HpSlider = GameObject.Find("Slider").GetComponent<Slider>();
    }
    public GoalOfAllYJ isGoal;//?골인 했는가

    private void Update()
    {
        // 슬라이더의 체력이 0이 되면 시간을 멈추고 점수판 내려오게!
        if (HpSlider.value > 0)
        { }
        else
        {
            Invoke("timeDelay", 3f);
        }
    }

    void timeDelay()
    {
        isGoal.isBossGoal = true;
        isGoal.isWindBoss = true;
        GameManager.instance.isWindBossGoal = true;
        PlayerPrefs.SetInt("isWindBossGoal", System.Convert.ToInt16(GameManager.instance.isWindBossGoal));
        
    }
}
