using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LJH_openingCutScene : MonoBehaviour
{
  

    // 비활성화 시 Invoke Coroutine 정지
    void OnDisable()
    {
        CancelInvoke();
        //StopAllCoroutines();
    }

    public Animator CameraAnim;

    public GameObject water1_1;
    public GameObject water1_2;
    public GameObject water1_3;
    public GameObject water1_4;

    public GameObject water2_1;
    public GameObject water2_2;
    public GameObject water2_3;
    public GameObject water2_4;

    public GameObject water3_1;
    public GameObject water3_2;
    public GameObject water3_3;
    public GameObject water3_4;
    public GameObject water3_5;

    public GameObject water4_1;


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
        
        water1_1On();
        voiceManager.isPlayer = true;
        GameManager.instance.hp = 3;
    }

    void water1_1On()
    {
        textScript.SetMsg(textdata.open_text[0]);
        water1_1.SetActive(true);
        InitIndex(0);
        Invoke("water1_2On", time - 0.5f);
    }

    void water1_2On()
    {
        water1_2.SetActive(true);
        InitIndex(1);
        Invoke("water1_3On", time - 0.5f);
    }

    void water1_3On()
    {
        textScript.SetMsg(textdata.open_text[1]);
        water1_3.SetActive(true);
        InitIndex(2);
        Invoke("water1_4On", time - 0.5f);
    }
    void water1_4On()
    {
        water1_4.SetActive(true);
        InitIndex(3);
        Invoke("water2_1On", time + 0.5f);
    }

    void water2_1On()
    {
        water1_1.SetActive(false);
        water1_2.SetActive(false);
        water1_3.SetActive(false);
        water1_4.SetActive(false);
        water2_1.SetActive(true);
        InitIndex(4);
        textScript.SetMsg(textdata.open_text[2]);
        Invoke("water2_2On", time - 0.5f);
    }

    void water2_2On()
    {
        water2_2.SetActive(true);
        InitIndex(5);
        Invoke("water2_3On", time+1.75f);
    }

    void water2_3On()
    {
        water2_3.SetActive(true);
        textScript.SetMsg("");
        InitIndex(6);
        Invoke("water2_4On", time - 1.1f);
    }
    void water2_4On()
    {
        water2_4.SetActive(true);
        textScript.SetMsg(textdata.open_text[3]);
        InitIndex(7);
        Invoke("water3_1On", time + 0.25f);
    }

    void water3_1On()
    {
        water2_1.SetActive(false);
        water2_2.SetActive(false);
        water2_3.SetActive(false);
        water2_4.SetActive(false);
        InitIndex(8);
        water3_1.SetActive(true);
        textScript.SetMsg(textdata.open_text[4]);
        Invoke("water3_2On", time - 0.75f);

    }
    void water3_2On()
    {
        water3_2.SetActive(true);
        InitIndex(9);
        Invoke("water3_3On", time-0.5f);

    }
    void water3_3On()
    {
        water3_3.SetActive(true);
        textScript.SetMsg(textdata.open_text[5]);
        InitIndex(10);
        Invoke("water3_4On", time);

    }
    void water3_4On()
    {
        water3_4.SetActive(true);
        textScript.SetMsg(textdata.open_text[6]);
        InitIndex(11);
        Invoke("water3_5On", time - 0.5f);

    }
    void water3_5On()
    {
        water3_5.SetActive(true);
        InitIndex(12);
        Invoke("water4_1On", time);
    }

    void water4_1On()
    {
        water3_1.SetActive(false);
        water3_2.SetActive(false);
        water3_3.SetActive(false);
        water3_4.SetActive(false);
        water3_5.SetActive(false);

        // Camera Shake
        CameraAnim.SetTrigger("shake");
        InitIndex(13);

        water4_1.SetActive(true);      
        textScript.SetMsg(textdata.open_text[7]);
        Invoke("Init", time + 0.5f);
    }



    void Init()
    {
        SceneManager.LoadScene("LobbyRoom");
    }

    public void SkipBtn_down()
    {
        SceneManager.LoadScene("LobbyRoom");
    }

    public bool[] ImageIndex = new bool[14];
    bool EffectSkip = false;
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            CancelInvoke();
            StopAllCoroutines();

            for (int i = 0; i < 14; ++i)
            {
                if (ImageIndex[i])
                {
                    if ((i == 0 || i == 2 || i == 4 || i == 7 || i == 8 || i == 10
                        || i == 11 || i == 13))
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
                water2_1On();
                break;
            case 4:
                water2_2On();
                break;
            case 5:
                water2_3On();
                break;
            case 6:
                water2_4On();
                break;
            case 7:
                water3_1On();
                break;
            case 8:
                water3_2On();
                break;
            case 9:
                water3_3On();
                break;
            case 10:
                water3_4On();
                break;
            case 11:
                water3_5On();
                break;
            case 12:
                water4_1On();
                break;
            case 13:
                SceneManager.LoadScene("LobbyRoom");
                break;
            default:
                break;
        }

    }
}