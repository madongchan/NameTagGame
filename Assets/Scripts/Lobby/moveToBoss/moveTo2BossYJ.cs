using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class moveTo2BossYJ : MonoBehaviour
{
    public Image WiNotYetBoss;
    bool isWindBoss = false;

    private void Start()
    {
        GetComponent<Button>().interactable = false;
    }
    private void FixedUpdate()
    {
        isWindBoss = System.Convert.ToBoolean(PlayerPrefs.GetInt("isWindBossGoal"));
        if (isWindBoss)
        {
            GetComponent<Button>().interactable = true;
            WiNotYetBoss.gameObject.SetActive(false);
        }
    }
    public void moveTo2BossStage()
    {
        SceneManager.LoadScene("CutScene_bos_Stage2");
    }
}
