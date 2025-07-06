using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class showScoreYJ : MonoBehaviour
{
    public Text timeT;
    public GameObject timeO;
    public Text itemT;
    public GameObject itemO;
    public Text heartT;
    public GameObject heartO;
    public Text enemyT;   
    public GameObject enemyO;    
    public Text stageT;
    public GameObject stageO;
    public Text totalT;
    public GameObject totalO;

    public GameObject inform;
    public GameObject touchP;

    GetScoresYJ score;
    public TotalScoresYJ totalS; // 플레이어 모드별로 얻은 점수 합치기 위함
    public TimerYJ timer;
    //goBoss1은 시간을 멈추고 점수판을 띄우기 위한 용도
    //GameManager.isWaterGoal은 보스 모드 해금을 위한 변수

    //public LJH_GoToBossStage goBoss1; //1 nor 골인 했는지 판단
    //public LJH_Boss_Stage1 goStage2; //1 boss 골인 했는지 판단
    public GoalOfAllYJ isGoal;

    public AudioSource bgm;
    public AudioClip bgmClip;
    public AudioClip stageclear;
    
    
    bool isOnetime = false;

    int killEnemyS = 0;
    int remainTimeS= 0;
    int remainHeartS = 0;
    public int total = 0;    

    private void Start()
    {
        GameManager.instance.killEnemyCount = 0;

        itemO.SetActive(false);
        heartO.SetActive(false);
        stageO.SetActive(false);
        enemyO.SetActive(false);
        totalO.SetActive(false);
        timeO.SetActive(false);
    }


    private void Update()
    {
        switch (GameManager.instance.hp)
        {
            case 3:
                remainHeartS = 100000;
                break;
            case 2:
                remainHeartS = 50000;
                break;
            case 1:
                remainHeartS = 25000;
                break;
            default:                
                break;
        } //남은 체력 점수

        killEnemyS = 15000 * GameManager.instance.killEnemyCount;

        if (isGoal.isGoal) //다른 스테이지는 ||으로 추가하면 될 듯!
        {
            

            Invoke("playClearSound", 4.0f);
            remainTimeS = 1000 * ((int)timer.limitTime + 1);

            StartCoroutine(STime());
            StartCoroutine(SItem());
            StartCoroutine(SHeart());
            StartCoroutine(SEnemy());
            StartCoroutine(SStage());
            StartCoroutine(STotal());

            StartCoroutine(Inform());
            StartCoroutine(moveLobby());
        }
    }

    IEnumerator STime()
    {
        yield return new WaitForSecondsRealtime(1.0f);
        timeT.text = remainTimeS.ToString();
        timeO.SetActive(true);
    }
    IEnumerator SItem()
    {
        yield return new WaitForSecondsRealtime(1.5f);
        itemT.text = (totalS.item).ToString();
        itemO.SetActive(true);
    }
    IEnumerator SHeart()
    {
        yield return new WaitForSecondsRealtime(2.0f);
        heartT.text = remainHeartS.ToString();
        heartO.SetActive(true);
    }
    IEnumerator SEnemy()
    {
        yield return new WaitForSecondsRealtime(2.5f);
        enemyT.text = killEnemyS.ToString();
        enemyO.SetActive(true);
    }
    IEnumerator SStage()
    {
        yield return new WaitForSecondsRealtime(3.0f);
        stageT.text = (totalS.stage).ToString();
        stageO.SetActive(true);
    }
    IEnumerator STotal()
    {
        yield return new WaitForSecondsRealtime(3.5f);
        total = remainTimeS + totalS.item + totalS.stage + killEnemyS + remainHeartS;
        totalT.text = total.ToString();
        totalO.SetActive(true);
    }
    IEnumerator Inform()
    {        
        yield return new WaitForSecondsRealtime(4.0f);
        if (isOnetime == false)
        {
            playClearSound();
            isOnetime = true;
        }
        inform.SetActive(true);
    }

    IEnumerator moveLobby()
    {
        yield return new WaitForSecondsRealtime(4.25f);
        touchP.SetActive(true);
        isGoal.isGoal = false;
    }
    void playClearSound()
    {
        // stage clear sound
        bgm.clip = stageclear;
        bgm.loop = false;
        bgm.Play();
        StartCoroutine(playBgm());
    }

    IEnumerator playBgm()
    {
        yield return new WaitForSecondsRealtime(2.5f);
        bgm.clip = bgmClip;
        bgm.loop = true;
        bgm.Play();
    }
}
