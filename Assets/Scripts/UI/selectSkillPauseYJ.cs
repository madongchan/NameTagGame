using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class selectSkillPauseYJ : MonoBehaviour
{
    public pauseTimeYJ time;

    public GameObject fanSkill;
    public GameObject colorSkill;
    public GameObject scissorSkill;


    private void Start()
    {
        fanSkill.SetActive(false);
        colorSkill.SetActive(false);
        scissorSkill.SetActive(false);
    }
    void Update()
    {
        if (gameObject.activeSelf)
        {
            time.Pause();
            StartCoroutine(HideScreen());
        }
        else
            time.Resume();

        // 보스까지 클리어하면 스킬 하나씩 보여줌
        // || (System.Convert.ToBoolean(PlayerPrefs.GetInt("isWaterBossGoal"))) 혹시 몰라서 붙여놓음
        if ((GameManager.instance.isWaterBossGoal))
            fanSkill.SetActive(true);
        if ((GameManager.instance.isWindBossGoal))
            colorSkill.SetActive(true);
        if ((GameManager.instance.isColorBossGoal))
            scissorSkill.SetActive(true);
    }
    public IEnumerator HideScreen()
    {
        yield return new WaitForSecondsRealtime(1.5f);
        gameObject.SetActive(false);
        time.Resume();
    }


}
