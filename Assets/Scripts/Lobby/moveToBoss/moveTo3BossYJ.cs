using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class moveTo3BossYJ : MonoBehaviour
{
    public Image CoNotYetBoss;
    bool isColorBoss = false;

    private void Start()
    {
        GetComponent<Button>().interactable = false;
    }
    private void FixedUpdate()
    {
        isColorBoss = System.Convert.ToBoolean(PlayerPrefs.GetInt("isColorBossGoal"));
        if (isColorBoss)
        {
            GetComponent<Button>().interactable = true;
            CoNotYetBoss.gameObject.SetActive(false);
        }
    }
    public void moveTo3BossStage()
    {
        SceneManager.LoadScene("CutScene_bos_Stage3");
    }
}
