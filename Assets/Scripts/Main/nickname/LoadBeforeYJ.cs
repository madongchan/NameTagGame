using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoadBeforeYJ : MonoBehaviour
{
    public Button ths;
    private void Update()
    {
        if (PlayerPrefs.HasKey("Name"))
            ths.interactable = true;
        else
            ths.interactable = false;
    }
    
    public void LoadBefore()
    {
            // ������ Ŭ���� �ߴ��� �޾ƿ���
            GameManager.instance.isWaterGoal = System.Convert.ToBoolean(PlayerPrefs.GetInt("isWaterNorGoal"));
            GameManager.instance.isWaterBossGoal = System.Convert.ToBoolean(PlayerPrefs.GetInt("isWaterBossGoal"));
            GameManager.instance.isWindGoal = System.Convert.ToBoolean(PlayerPrefs.GetInt("isWindNorGoal"));
            GameManager.instance.isWindBossGoal = System.Convert.ToBoolean(PlayerPrefs.GetInt("isWindBossGoal"));
            GameManager.instance.isColorGoal = System.Convert.ToBoolean(PlayerPrefs.GetInt("isColorNorGoal"));
            GameManager.instance.isColorBossGoal = System.Convert.ToBoolean(PlayerPrefs.GetInt("isColorBossGoal"));
            GameManager.instance.isClassGoal = System.Convert.ToBoolean(PlayerPrefs.GetInt("isScissorNorGoal"));
            GameManager.instance.isClassBossGoal = System.Convert.ToBoolean(PlayerPrefs.GetInt("isScissorBossGoal"));

            // �ְ� ���� �޾ƿ���
            GameManager.instance.topWaterNor = PlayerPrefs.GetInt("WaterNor");
            GameManager.instance.topWaterBoss = PlayerPrefs.GetInt("WaterBoss");
            GameManager.instance.topWindNor = PlayerPrefs.GetInt("WindNor");
            GameManager.instance.topWindBoss = PlayerPrefs.GetInt("WindBoss");
            GameManager.instance.topColorNor = PlayerPrefs.GetInt("ColorNor");
            GameManager.instance.topColorBoss = PlayerPrefs.GetInt("ColorBoss");
            GameManager.instance.topClassNor = PlayerPrefs.GetInt("ScissorNor");
            GameManager.instance.topClassBoss = PlayerPrefs.GetInt("ScissorBoss");
        }
    }
