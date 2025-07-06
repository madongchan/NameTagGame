using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class moveToBoss1YJ : MonoBehaviour
{
    public Image WaNotYetBoss;
    bool isWaterBoss = false;

    private void Start()
    {
        GetComponent<Button>().interactable = false;
    }
    private void FixedUpdate()
    {
        isWaterBoss = System.Convert.ToBoolean(PlayerPrefs.GetInt("isWaterBossGoal"));

        //if (GameManager.instance.isWaterGoal)
        //{
        //    GetComponent<Button>().interactable = true;
        //    WaNotYetBoss.gameObject.SetActive(false);
        //}
        if(isWaterBoss)
        {
            GetComponent<Button>().interactable = true;
            WaNotYetBoss.gameObject.SetActive(false);
        }
    }
    public void moveTo1BossStage()
    {
        SceneManager.LoadScene("CutScene_bos_Stage1");
    }
}
