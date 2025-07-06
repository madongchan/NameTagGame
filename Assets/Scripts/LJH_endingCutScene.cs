using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LJH_endingCutScene : MonoBehaviour
{
    public GameObject TEXT;
    public GameObject SkipBtn;
    public float timer;
    public Text timerT;
    public GameObject timerG;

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

    public GameObject water2_1;
    public GameObject water2_2;
    public GameObject water2_3;
    public GameObject water2_4;

    public GameObject water3_1;
    public GameObject water3_2;
    public GameObject water3_3;
    public GameObject water3_4;
    public GameObject water3_5;


    public GameObject BG;

    public float time;

    public LJH_CutSceneText textScript;
    public LJH_TextData textdata;

    // 엔딩 컷씬에 자막 안나오게 하기 위함
    public GameObject sub;


    public AudioSource endAudio;
    public AudioSource mainAudio;
    public AudioSource comAudio;
    public AudioClip gameCom;

    public LJH_voiceManager voiceManager;

    // Start is called before the first frame update
    void Start()
    {
        //timer = 3;
        Time.timeScale = 1;

        water1_1On();
        voiceManager.isPlayer = true;
    }

    void water1_1On()
    {
        textScript.SetMsg(textdata.close_text[0]);
        water1_1.SetActive(true);
        InitIndex(0);
        Invoke("water1_2On", time+1.5f);
    }

    void water1_2On()
    {
        textScript.SetMsg(textdata.close_text[1]);
        water1_2.SetActive(true);
        InitIndex(1);
        Invoke("water1_3On", time);
    }

    void water1_3On()
    {
        voiceManager.isChar = true;
        textScript.SetMsg("");
        water1_3.SetActive(true);
        voiceManager.isPlayer = false;
        textScript.SetMsg(textdata.close_text[2]);
        InitIndex(2);
        Invoke("water1_4On", time - 0.75f);
    }
    void water1_4On()
    {
        water1_4.SetActive(true);
        InitIndex(3);
        Invoke("water2_1On", time - 0.5f);
    }

    void water2_1On()
    {
        water1_1.SetActive(false);
        water1_2.SetActive(false);
        water1_3.SetActive(false);
        water1_4.SetActive(false);
        water2_1.SetActive(true);
        InitIndex(4);
        voiceManager.isPlayer = true;
        textScript.SetMsg(textdata.close_text[3]);
        Invoke("water2_2On", time - 0.5f);
    }

    void water2_2On()
    {
        water2_2.SetActive(true);
        InitIndex(5);
        Invoke("water2_3On", time-0.25f);
    }

    void water2_3On()
    {
        textScript.SetMsg("");
        water2_3.SetActive(true);
        InitIndex(6);
        Invoke("water2_4On", time - 1.1f);
    }
    void water2_4On()
    {
        textScript.SetMsg(textdata.close_text[4]);
        water2_4.SetActive(true);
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
        voiceManager.isPlayer = false;
        textScript.SetMsg(textdata.close_text[5]);
        Invoke("water3_2On", time - 0.5f);

    }
    void water3_2On()
    {
        water3_2.SetActive(true);
        Invoke("water3_3On", time );
        InitIndex(9);
    }
    void water3_3On()
    {
        water3_3.SetActive(true);
        voiceManager.isPlayer = true;
        textScript.SetMsg(textdata.close_text[6]);
        InitIndex(10);
        Invoke("water3_4On", time + 1.8f);

    }
    void water3_4On()
    {
        water3_4.SetActive(true);
        voiceManager.isPlayer = true;
        InitIndex(11);
        Invoke("water3_5On", time -3.0f);

    }
    void water3_5On()
    {
        textScript.SetMsg(textdata.close_text[7]);
        InitIndex(12);
        Invoke("water3_6On", time + 3.0f);
    }
    void water3_6On()
    {
        water3_1.SetActive(false);
        water3_2.SetActive(false);
        water3_3.SetActive(false);
        water3_4.SetActive(false);
        water3_5.SetActive(false);

        voiceManager.isPlayer = false;
        sub.SetActive(false);
        

        endAudio.Stop();
        mainAudio.Stop();
        comAudio.clip = gameCom;
        comAudio.Play();


        water3_5.SetActive(true);
    }


    void Init()
    {
        SceneManager.LoadScene("LobbyRoom");
    }

    public void SkipBtn_down()
    {
        textScript.EffectSkip();
        textScript.Audio.volume = 0;
        CancelInvoke();
        
        water3_5.SetActive(true);
        timerG.SetActive(false);
        TEXT.SetActive(false);
        SkipBtn.SetActive(false);
        water3_6On();
        
    }

   
    public bool[] ImageIndex = new bool[13];
    bool EffectSkip = false;
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            CancelInvoke();
            StopAllCoroutines();

            for (int i = 0; i < 13; ++i)
            {
                if (ImageIndex[i])
                {
                    if ((i == 0 || i == 1 || i == 2 || i == 4 || i == 7 || i == 8 || i == 10 || i == 12))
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
                water3_6On();
                break;

            default:
                break;
        }

    }
}