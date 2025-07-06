using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 게임 오버 상태를 표현하고, 게임 점수와 UI를 관리하는 게임 매니저
// 씬에는 단 하나의 게임 매니저만 존재할 수 있다.
public class GameManager : MonoBehaviour
{
    public static GameManager instance; // 싱글톤을 할당할 전역 변수
    private int maxHP = 3; //*
    [Header("플레이어 체력 변수")]
    public int hp = 3; //*플레이어 체력
    [HideInInspector]
    public bool isBounciongTime = false;//?공격 받을때 튕기는 시간
    [HideInInspector]
    public bool BlinkTime = false;//체력 깍여서 깜빡이는 시간
    //[HideInInspector]
    public bool isInvincibilityTime = false;//?무적시간
    [HideInInspector]
    public bool isEqualColor; // 색깔 같은지 보는거
    [Header("플레이어 사망 변수")]
    public bool isDie = false; //? 게임 오버 상태
                               //public GameObject gameoverUI; // 게임 오버시 활성화 할 UI 게임 오브젝트
    [Header("플레이어 조작 버튼 변수")]
    public bool isLeftBtn = false; //?버튼: 플레이어가 왼쪽으로 가는지
    public bool isRightBtn = false; //?버튼: 플레이어가 왼쪽으로 가는지
    public bool isJumpBtn = false; //?버튼: 플레이어가 점프 하는지

    // 스킬을 바꾸려고 할 때 어떤 모드로 바꿀 것인지
    public bool isWaterMod = false;
    public bool isFanMod = false;
    public bool isColorMod = false;
    public bool isScissorsMod = false;

    public bool isSkillBtn = false; //? 스킬을 쓰는가?

    public bool isWaterGoal = false; //보스 모드 활성화 여부
    public bool isWaterBossGoal = false;
    public bool isWindGoal = false;
    public bool isWindBossGoal = false;
    public bool isColorGoal = false;
    public bool isColorBossGoal = false;
    public bool isClassGoal = false;
    public bool isClassBossGoal = false;


    public int killEnemyCount = 0; //한 스테이지에서 처치한 적의 개수 파악

    public int topWaterNor = 0; //최고 점수를 로비룸에 띄우기 위한 변수
    public int topWaterBoss = 0;
    public int topWindNor = 0;
    public int topWindBoss = 0;
    public int topColorNor = 0;
    public int topColorBoss = 0;
    public int topClassNor = 0;
    public int topClassBoss = 0;

    public double bgmSound = 1.0f;
    public double sfxSound = 1.0f;

    //private int score = 0; // 게임 점수

    // 게임 시작과 동시에 싱글톤을 구성
    void Awake()
    {
        //씬이 바뀌어도 사라지지 않게
        DontDestroyOnLoad(gameObject);


        // 싱글톤 변수 instance가 비어있는가?
        if (instance == null)
        {
            // instance가 비어있다면(null) 그곳에 자기 자신을 할당
            instance = this;
        }
        else
        {
            // instance에 이미 다른 GameManager 오브젝트가 할당되어 있는 경우

            // 씬에 두개 이상의 GameManager 오브젝트가 존재한다는 의미.
            // 싱글톤 오브젝트는 하나만 존재해야 하므로 자신의 게임 오브젝트를 파괴
            //Debug.LogWarning("씬에 두개 이상의 게임 매니저가 존재합니다!");
            Destroy(gameObject);
        }
    }
    void OnEnable()
    {
        // 씬 매니저의 sceneLoaded에 체인을 건다.
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    // 체인을 걸어서 이 함수는 매 씬마다 호출된다.
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isLeftBtn = false;
        isRightBtn = false;
        isJumpBtn = false;
        isSkillBtn = false;
    }
    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    void Start()
    {
        hp = maxHP;

        //*if WaterNor isn't Score, init Score 
        if (!PlayerPrefs.HasKey("WaterNor"))
        {
            topWaterNor = 0;
            topWaterBoss = 0;
        }
    }

    // void Update()
    // {
    //     if (hp <= 0)
    //     {
    //         isLeftBtn = false;
    //         isRightBtn = false;
    //         isJumpBtn = false;
    //         isSkillBtn = false; 
    //     }
    // }
    //체력 -1 되는 메서드
    public void SubtractHP()
    {
        //체력이 1이상일때와 무적시간이 아닐때 체력이 떨어지게끔
        if (1 <= hp && !isInvincibilityTime)
        {
            //Debug.Log("isInvincibilityTime: "+isInvincibilityTime);
            hp--;
            if (hp <= 0)
            {
                isLeftBtn = false;
                isRightBtn = false;
                isJumpBtn = false;
                isSkillBtn = false;
            }
        }
    }
    public void UnBounciongTimeFun()
    {
        StartCoroutine("UnBounciongTime");
    }
    public void UnBlinkTimeFun()
    {
        StartCoroutine("UnBlinkTime");
    }
    public void UnInvincibilityFun()
    {
        StartCoroutine("UnInvincibilityTime");
    }
    IEnumerator UnBounciongTime()// 쓰러지는 시간
    {
        yield return new WaitForSeconds(1f);
        GameManager.instance.isBounciongTime = false;
    }
    IEnumerator UnBlinkTime()// 무적시간 
    {
        yield return new WaitForSeconds(5f);
        GameManager.instance.BlinkTime = false;
    }
    IEnumerator UnInvincibilityTime()// 무적시간 
    {
        yield return new WaitForSeconds(3f);
        GameManager.instance.isInvincibilityTime = false;
    }


}