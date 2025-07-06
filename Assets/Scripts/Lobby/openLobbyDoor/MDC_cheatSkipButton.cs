using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MDC_cheatSkipButton : MonoBehaviour
{
    public void Open1nor()
    {
        GameManager.instance.hp = 3;
        SceneManager.LoadScene("nor_Stage1");
    }
    public void Open1bos()
    {
        GameManager.instance.hp = 3;
        GameManager.instance.isWaterGoal = true;
        SceneManager.LoadScene("bos_Stage1");
    }
    public void Open2nor()
    {
        GameManager.instance.hp = 3;
        GameManager.instance.isWaterBossGoal = true;
        PlayerPrefs.SetInt("isWaterBossGoal", System.Convert.ToInt16(GameManager.instance.isWaterBossGoal));
        SceneManager.LoadScene("nor_Stage2");
    }
    public void Open2Bos()
    {
        GameManager.instance.hp = 3;
        GameManager.instance.isWindGoal = true;
        PlayerPrefs.SetInt("isWaterBossGoal", System.Convert.ToInt16(GameManager.instance.isWaterBossGoal));
        SceneManager.LoadScene("bos_Stage2");
    }
    public void Open3nor()
    {
        GameManager.instance.hp = 3;
        GameManager.instance.isWindBossGoal = true;
        PlayerPrefs.SetInt("isWaterBossGoal", System.Convert.ToInt16(GameManager.instance.isWaterBossGoal));
        PlayerPrefs.SetInt("isWindBossGoal", System.Convert.ToInt16(GameManager.instance.isWindBossGoal));
        SceneManager.LoadScene("nor_Stage3");
    }
    public void Open3bos()
    {
        GameManager.instance.hp = 3;
        GameManager.instance.isColorGoal = true;
        PlayerPrefs.SetInt("isWaterBossGoal", System.Convert.ToInt16(GameManager.instance.isWaterBossGoal));
        PlayerPrefs.SetInt("isWindBossGoal", System.Convert.ToInt16(GameManager.instance.isWindBossGoal));
        SceneManager.LoadScene("bos_Stage3");
    }
    public void Open4nor()
    {
        GameManager.instance.hp = 3;
        GameManager.instance.isColorBossGoal = true;
        PlayerPrefs.SetInt("isWaterBossGoal", System.Convert.ToInt16(GameManager.instance.isWaterBossGoal));
        PlayerPrefs.SetInt("isWindBossGoal", System.Convert.ToInt16(GameManager.instance.isWindBossGoal));
        PlayerPrefs.SetInt("isColorBossGoal", System.Convert.ToInt16(GameManager.instance.isColorBossGoal));
        SceneManager.LoadScene("nor_Stage4");
    }
    public void Open4bos()
    {
        GameManager.instance.hp = 3;
        GameManager.instance.isClassGoal = true;
        PlayerPrefs.SetInt("isWaterBossGoal", System.Convert.ToInt16(GameManager.instance.isWaterBossGoal));
        PlayerPrefs.SetInt("isWindBossGoal", System.Convert.ToInt16(GameManager.instance.isWindBossGoal));
        PlayerPrefs.SetInt("isColorBossGoal", System.Convert.ToInt16(GameManager.instance.isColorBossGoal));
        SceneManager.LoadScene("bos_Stage4");
    }

    public void MainScene()
    {
        SceneManager.LoadScene("MainScene");
    }
    public void Endding()
    {
        SceneManager.LoadScene("EndingCutScene");
    }
}
