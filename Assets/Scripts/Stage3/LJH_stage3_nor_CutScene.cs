using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LJH_stage3_nor_CutScene : MonoBehaviour
{
   

    // 비활성화 시 Invoke Coroutine 정지
    void OnDisable()
    {
        CancelInvoke();
        //StopAllCoroutines();
    }

    public GameObject water1_1;
    public GameObject water1_2;
    public GameObject water1_3;
    public GameObject water1_4;
    public GameObject water1_5;

    public GameObject water2_1;
    public GameObject water2_2;
    public GameObject water2_3;
    public GameObject water2_4;
    public GameObject water2_5;

    public LJH_CutSceneText textScript;
    public LJH_TextData textdata;

    public GameObject BG;

    public float time;

    // Start is called before the first frame update
    void Start()
    {
       // timer = 3;
        water1_1On();

        GameManager.instance.hp = 3;
    }

    void water1_1On()
    {
        textScript.SetMsg(textdata.nor_3_text[0]);
        water1_1.SetActive(true);
        InitIndex(0);
        Invoke("water1_2On", time);
    }

    void water1_2On()
    {
        
        water1_2.SetActive(true);
        InitIndex(1);
        Invoke("water1_3On", time - 0.75f);
    }

    void water1_3On()
    {
        textScript.SetMsg(textdata.nor_3_text[1]);
        water1_3.SetActive(true);
        InitIndex(2);
        Invoke("water1_4On", time - 0.75f);
    }
    void water1_4On()
    {
        
        water1_4.SetActive(true);
        InitIndex(3);
        Invoke("water1_5On", time);
    }
    void water1_5On()
    {
        textScript.SetMsg(textdata.nor_3_text[2]);
        water1_5.SetActive(true);
        InitIndex(4);
        Invoke("water2_1On", time);
    }

    void water2_1On()
    {
        textScript.SetMsg("");
        water1_1.SetActive(false);
        water1_2.SetActive(false);
        water1_3.SetActive(false);
        water1_4.SetActive(false);
        water1_5.SetActive(false);

        water2_1.SetActive(true);
        //Invoke("water2_2On", time - 0.75f);
        InitIndex(5);
        Invoke("water2_2On", time - 0.75f);
    }

    void water2_2On()
    {
        
        water2_2.SetActive(true);
        InitIndex(6);
        Invoke("water2_3On", time - 0.5f);
    }

    void water2_3On()
    {
        textScript.SetMsg(textdata.nor_3_text[3]);
        water2_3.SetActive(true);
        InitIndex(7);
        Invoke("water2_4On", time);
    }

    void water2_4On()
    {
        textScript.SetMsg(textdata.nor_3_text[4]);
        water2_4.SetActive(true);
        InitIndex(8);
        Invoke("water2_5On", time+1.25f);
    }
    void water2_5On()
    {
        textScript.SetMsg(textdata.nor_3_text[5]);
        water2_5.SetActive(true);
        InitIndex(9);
        Invoke("Init", time+0.75f);
    }

    void Init()
    {

        SceneManager.LoadScene("nor_Stage3");
    }

    public void SkipBtn_down()
    {
        SceneManager.LoadScene("nor_Stage3");
    }

    public bool[] ImageIndex = new bool[10];
    bool EffectSkip = false;
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            CancelInvoke();
            StopAllCoroutines();

            for (int i = 0; i < 10; ++i)
            {
                if (ImageIndex[i])
                {
                    if ((i == 0 || i == 2 || i == 4 || i == 7 || i == 8 || i == 9))
                    {
                        if (!EffectSkip)
                        {
                            textScript.EffectSkip();
                            EffectSkip = true;
                            StartCoroutine(Delay(i));
                        }
                        else
                        {
                            SwitchImage(i);
                            EffectSkip = false;
                        }
                    }
                    else
                    {
                        SwitchImage(i);
                    }

                    break;
                }
            }
        }
    }

    IEnumerator Delay(int iTemp)
    {
        yield return new WaitForSeconds(0.75f);
        SwitchImage(iTemp);
        EffectSkip = false;
    }

    void InitIndex(int iIndex)
    {
        for (int i = 0; i < ImageIndex.Length; ++i)
            ImageIndex[i] = false;
        ImageIndex[iIndex] = true;
    }

    void SwitchImage(int iIndex)
    {
        switch (iIndex)
        {
            case 0:
                water1_2On();
                break;
            case 1:
                water1_3On();
                break;
            case 2:
                water1_4On();                
                break;
            case 3:
                water1_5On();
                
                break;
            case 4:
                water2_1On();
                
                break;
            case 5:
                water2_2On();
                
                break;
            case 6:
                water2_3On();
                
                break;
            case 7:
                water2_4On();
                break;
            case 8:
                water2_5On();
                break;
            case 9:
                SceneManager.LoadScene("nor_Stage3");
                break;
            default:
                break;
        }

    }
}