using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class moveToStages : MonoBehaviour
{
    public void moveTo1NormalStage()
    {
        SceneManager.LoadScene("CutScene_nor_Stage1");
    }
    public void moveTo1BossStage()
    {
        SceneManager.LoadScene("CutScene_bos_Stage1");
    }
    public void moveTo2NormalStage()
    {
        SceneManager.LoadScene("CutScene_nor_Stage2");
    }
    public void moveTo2BossStage()
    {
        SceneManager.LoadScene("CutScene_bos_Stage2");
    }
    public void moveTo3NormalStage()
    {
        SceneManager.LoadScene("CutScene_nor_Stage3");
    }
    public void moveTo3BossStage()
    {
        SceneManager.LoadScene("CutScene_bos_Stage3");
    }
    public void moveTo4NormalStage()
    {
        SceneManager.LoadScene("CutScene_nor_Stage4");
    }
    public void moveTo4BossStage()
    {
        SceneManager.LoadScene("CutScene_bos_Stage4");
    }
    public void moveToEndding()
    {
        SceneManager.LoadScene("EndingCutScene");
    }
}

