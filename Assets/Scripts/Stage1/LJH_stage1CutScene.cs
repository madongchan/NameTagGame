using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LJH_stage1CutScene : MonoBehaviour
{  

    // 비활성화 시 Invoke Coroutine 정지
    void OnDisable()
    {
        CancelInvoke();
        StopAllCoroutines();
    }
   
    public GameObject[] water = new GameObject[7];

    public bool[] ImageIndex = new bool[7];
    bool EffectSkip = false;

    public GameObject BG;

    public float time;

    public LJH_CutSceneText textScript;
    public LJH_TextData textdata;

    //public AudioSource Audio;
    //public AudioClip page;

    public LJH_voiceManager voiceManager;

    // Start is called before the first frame update
    void Start()
    {
      //  timer = 3;
        
        //voiceManager.isPlayer = true;
        textScript.voiceManager.isPlayer = true;

        GameManager.instance.hp = 3;
        for (int i = 0; i < ImageIndex.Length; ++i)
            ImageIndex[i] = false;
        water1_1On();
    }

    void water1_1On()
    {
        textScript.SetMsg(textdata.nor_1_text[0]);
        water[0].SetActive(true);
        InitIndex(0);
        Invoke("water1_2On", time + 0.6f);
    }

    void water1_2On()
    {
        textScript.SetMsg(textdata.nor_1_text[1]);
        water[1].SetActive(true);
        InitIndex(1);
        Invoke("water1_3On", time - 0.5f);
    }

    void water1_3On()
    {
        water[2].SetActive(true);
        InitIndex(2);
        Invoke("water2_1On", time);
    }

    void water2_1On()
    {
        water[0].SetActive(false);
        water[1].SetActive(false);
        water[2].SetActive(false);
        water[3].SetActive(true);
        InitIndex(3);
        textScript.SetMsg(textdata.nor_1_text[2]);
        Invoke("water2_2On", time);
    }

    void water2_2On()
    {
        water[4].SetActive(true);
        InitIndex(4);
        textScript.SetMsg(textdata.nor_1_text[3]);
        Invoke("water2_3On", time);
    }

    void water2_3On()
    {
        water[5].SetActive(true);
        InitIndex(5);

        textScript.SetMsg(textdata.nor_1_text[4]);
        Invoke("water2_4On", time - 0.75f);
    }

    void water2_4On()
    {
        water[6].SetActive(true);
        InitIndex(6);
        Invoke("Init", time + 0.5f);        
    }


    void Init()
    {
        SceneManager.LoadScene("nor_Stage1");
    }

    public void SkipBtn_down()
    {
        SceneManager.LoadScene("nor_Stage1");
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            CancelInvoke();
            StopAllCoroutines();

            for (int i = 0; i < water.Length; ++i)
            {
                if (ImageIndex[i])
                {
                    if ((i == 0 || i == 1 || i == 3 || i == 4 || i == 5))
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
                water2_1On();
                break;
            case 3:
                water2_2On();
                break;
            case 4:
                water2_3On();
                break;
            case 5:
                water2_4On();
                break;
            case 6:
                SceneManager.LoadScene("nor_Stage1");
                break;
            default:
                break;
        }

    }
}
