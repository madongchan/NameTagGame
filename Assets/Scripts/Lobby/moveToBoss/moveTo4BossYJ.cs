using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class moveTo4BossYJ : MonoBehaviour
{
    public Image SiNotYetBoss;
    bool isScissorBoss = false;

    private void Start()
    {
        GetComponent<Button>().interactable = false;
    }
    private void FixedUpdate()
    {
        isScissorBoss = System.Convert.ToBoolean(PlayerPrefs.GetInt("isScissorBossGoal"));
        if (isScissorBoss)
        {
            GetComponent<Button>().interactable = true;
            SiNotYetBoss.gameObject.SetActive(false);
        }
    }
    public void moveTo4BossStage()
    {
        SceneManager.LoadScene("CutScene_bos_Stage4");
    }
}
