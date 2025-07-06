using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.UI;

public class MDC_3StageBossMove : MonoBehaviour
{
    public MDC_CliptPatten clippatten;
    public float Speed;
    private bool isDeath = false;
    private bool isHurt = false;
    Rigidbody2D rigid;
    public int nextMove = 1;
    float nextThinkTime;

    public SpriteRenderer playerRenderer;
    private Animator anim;
    private BoxCollider2D boxCol;
    [HideInInspector] public int UnDuplicate = 1; // 전의 불빛과 다르게 나오게끔 하는 변수
    public GameObject LeftBossBulletPosition, RightBossBulletPosition;
    public GameObject leftdustSpownPosition, leftdusttarget, rightdustSpownPosition, rightdusttarget;
    public GameObject dust;
    public int dustNum = 0; // 씬에 있는 먼지덩이 숫자
    public Slider hpSlider;
    bool isTrueBossBulletPatten = false;
    bool isTrueClipPatten = false;
    [Header("클립패턴이 나올 확률")]
    [SerializeField][Range(0f, 100f)] float clipPercentage;
    bool isOneTime = false;
    bool isOneTime1 = false;
    [Header("사운드")]
    public AudioSource Audio;
    public AudioClip DustShootSound;
    public AudioClip BulletHellSound;
    public AudioClip ColorWallSound;
    public AudioClip HpDownSound;
    public AudioClip bossExp;
    [Space(10f)]
    public GameObject boom1;
    public GameObject boom2;
    public GameObject boom3;

    public Animator a_boom1;
    public Animator a_boom2;
    public Animator a_boom3;

    public GoalOfAllYJ isGoal;

    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        boxCol = GetComponent<BoxCollider2D>();
    }
    void Update()
    {
        if (nextMove == 1)
            playerRenderer.flipX = true;
        else if (nextMove == -1)
            playerRenderer.flipX = false;

        //*총알 뿜는 위치 조정 -1이 왼쪽으로 이동 1이 오른쪽으로 이동
        if (nextMove == -1)
        {
            LeftBossBulletPosition.SetActive(true);
            RightBossBulletPosition.SetActive(false);

            leftdustSpownPosition.SetActive(true);
            leftdusttarget.SetActive(true);

            rightdustSpownPosition.SetActive(false);
            rightdusttarget.SetActive(false);
        }
        else if (nextMove == 1)
        {
            LeftBossBulletPosition.SetActive(false);
            RightBossBulletPosition.SetActive(true);

            leftdustSpownPosition.SetActive(false);
            leftdusttarget.SetActive(false);

            rightdustSpownPosition.SetActive(true);
            rightdusttarget.SetActive(true);
        }

        if (hpSlider.value <= 0)
        {
            //!보스 죽음
            StopAllCoroutines();
            isDeath = true;
            rigid.velocity = Vector2.zero;
            anim.SetTrigger("daeth");
            if (isOneTime1 == false)
            {
                boom1.SetActive(true);
                a_boom1.SetTrigger("isBoom");
                Invoke("f_boom2", 0.5f);
                // Debug.Log("1?");
                isOneTime1 = true;
            }

            if (isOneTime == false)
            {
                Audio.Stop();
                Audio.clip = bossExp;
                Audio.Play();
                isOneTime = true;
            }
        }
    }
    void FixedUpdate()
    {
        if (isDeath == false)
        {
            // Movement
            //transform.Translate(Vector3.right * nextMove * Speed, Space.Self);
            rigid.velocity = new Vector2(nextMove * Speed, rigid.velocity.y);

            Vector2 frontVec = new Vector2(rigid.position.x + ((float)nextMove * 3), rigid.position.y);
            //Debug.DrawRay(frontVec, Vector3.down * 10, new Color(0, 1, 0));
            RaycastHit2D rayHit = Physics2D.Raycast(frontVec, Vector3.down, 10, LayerMask.GetMask("Ground"));

            if (rayHit.collider == null)
            {
                nextMove *= -1;

                GetRandomNumber();
                GiveRandomNumber();
                switch (UnDuplicate)
                {
                    case 1:
                        anim.SetTrigger("red");
                        break;
                    case 2:
                        anim.SetTrigger("green");
                        break;
                    case 3:
                        anim.SetTrigger("blue");
                        break;
                }
                //*퍼센트 확률로 안보이는곳에 주차시키고 클립패턴 실행
                if (Dods_ChanceMaker.GetThisChanceResult_Percentage(clipPercentage))
                {
                    Audio.Stop();
                    Audio.clip = ColorWallSound;
                    Audio.Play();
                    isTrueClipPatten = true;
                    Speed = 0;
                    clippatten.isColorWallMove = true;
                    //Debug.Log("클립패턴 시작");
                    StartCoroutine("speed15");
                }
            }
        }
    }
    private int GetRandomNumber() //*전에 쓰던 값 제외한 랜덤 값 반환
    {
        var exclude = new HashSet<int>() { UnDuplicate };
        var range = Enumerable.Range(1, 4).Where(i => !exclude.Contains(i));
        //Debug.Log("제외된 값 : " + UnDuplicate);
        var rand = new System.Random();
        int index = rand.Next(0, 3 - exclude.Count);
        UnDuplicate = range.ElementAt(index);
        //Debug.Log("현재 바뀐 값: " + UnDuplicate);
        return range.ElementAt(index);
    }
    public int GiveRandomNumber()
    {
        return UnDuplicate;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (isDeath == false)
        {
            if (other.CompareTag("BossBulletPosition_Stage3"))
            {
                //*퍼센트 확률로 지정된 곳에서 먼지덩이 패턴 시작
                if (isTrueBossBulletPatten == false && isTrueClipPatten == false && isHurt == false)
                {
                    //Debug.Log("먼지덩이 패턴 시작");
                    dustCrate();
                }
            }

            if (other.gameObject.CompareTag("redpaperbunch") && isHurt == false)
            {
                if (UnDuplicate == 1)
                {
                    //*색이 같은 종이를 먹어서 체력이 깍임
                    bosshpdown();
                }
                else
                {
                    //*색이 다른 종이를 먹어서 물총알 패턴 시작
                    bossbulletStart();
                }
            }
            if (other.gameObject.CompareTag("greenpaperbunch") && isHurt == false)
            {
                if (UnDuplicate == 2)
                {
                    //*색이 같은 종이를 먹어서 체력이 깍임
                    bosshpdown();
                }
                else
                {
                    //*색이 다른 종이를 먹어서 물총알 패턴 시작
                    bossbulletStart();
                }
            }
            if (other.gameObject.CompareTag("bluepaperbunch") && isHurt == false)
            {
                if (UnDuplicate == 3)
                {
                    //*색이 같은 종이를 먹어서 체력이 깍임
                    bosshpdown();
                }
                else
                {
                    //*색이 다른 종이를 먹어서 물총알 패턴 시작
                    bossbulletStart();
                }
            }
        }
    }
    private void dustCrate()
    {
        if (hpSlider.value > 0.5f)
        {
            if (dustNum == 1)
            {
                return;
            }
            else
            {
                bossDustShootStart();
                dustNum++;
            }
        }
        else
        {
            if (dustNum == 2)
            {
                return;
            }
            else if (dustNum == 1)
            {
                bossDustShootStart();
                dustNum++;
            }
            else
            {
                bossDustShootStart();
                dustNum = 2;
            }
        }
    }
    private void bosshpdown()
    {
        if (isHurt)
            return;

        Audio.Stop();
        Audio.clip = HpDownSound;
        Audio.Play();
        bossHurtStart();
    }
    void f_boom2()
    {
        // Debug.Log("2?");
        boom1.SetActive(false);
        boom2.SetActive(true);
        a_boom2.SetTrigger("isBoom");
        Audio.Play();
        Invoke("f_boom3", 0.5f);
    }
    void f_boom3()
    {
        boom2.SetActive(false);
        boom3.SetActive(true);
        a_boom3.SetTrigger("isBoom");
        Audio.Play();
        Invoke("f_boom4", 0.5f);

    }

    void f_boom4()
    {
        boom3.SetActive(false);

        boom1.SetActive(true);
        a_boom1.SetTrigger("isBoom");
        Audio.Play();
        Invoke("boomClear", 0.5f);

    }
    void boomClear()
    {
        CancelInvoke();
        StopAllCoroutines();

        boom1.SetActive(false);
        boom2.SetActive(false);
        boom3.SetActive(false);


        isGoal.isGoal = true;
        isGoal.isBossGoal = true;
        isGoal.isColBoss = true;
        GameManager.instance.isColorBossGoal = true;
        GameManager.instance.isColorGoal = true;
        PlayerPrefs.SetInt("isColorBossGoal", System.Convert.ToInt16(GameManager.instance.isColorBossGoal));
    }
    private void bossbulletStart()
    {
        Audio.Stop();
        Audio.clip = BulletHellSound;
        Audio.Play();
        Audio.loop = true;
        isTrueBossBulletPatten = true;
        Speed = 0;
        gameObject.GetComponent<MDC_FireBullets>().enabled = true;
        //Debug.Log("물총알 패턴 시작");
        StartCoroutine("BulletTime");
    }
    IEnumerator BulletTime()
    {
        yield return new WaitForSeconds(6.5f);
        //Debug.Log("물총알 패턴 끝");
        gameObject.GetComponent<MDC_FireBullets>().enabled = false;
        yield return new WaitForSeconds(5.5f);
        Audio.loop = false;
        isTrueBossBulletPatten = false;
        Speed = 15f;
    }
    IEnumerator speed15()
    {
        yield return new WaitForSeconds(10f);
        //Debug.Log("클립패턴 끝");
        clippatten.ColorWallDown = true;
        clippatten.ClipUp = true;
        Speed = 15f;
        yield return new WaitForSeconds(3f);
        isTrueClipPatten = false;
    }

    public void bossHurtStart()
    {
        isHurt = true;
        anim.SetBool("hurt", true);
        Speed = 0f;
        hpSlider.value -= 0.25f;
        StartCoroutine("bossHurtEnd");
    }
    IEnumerator bossHurtEnd()
    {
        yield return new WaitForSeconds(2f);
        anim.SetBool("hurt", false);
        if (GiveRandomNumber() == 1)
        {
            anim.SetTrigger("red");
        }
        else if (GiveRandomNumber() == 2)
        {
            anim.SetTrigger("green");
        }
        else
        {
            anim.SetTrigger("blue");
        }
        Speed = 15.0f;
        yield return new WaitForSeconds(0.5f);
        isHurt = false;
    }

    public void bossDustShootStart()
    {
        anim.SetBool("shoot", true);
        Speed = 0f;
        StartCoroutine("bossDustShootEnd");
    }
    IEnumerator bossDustShootEnd()
    {
        yield return new WaitForSeconds(0.8f);
        Audio.Stop();
        Audio.clip = BulletHellSound;
        Audio.Play();
        if (dustNum == 0)
        {
            if (nextMove == -1)
            {
                Instantiate(dust, new Vector3(leftdustSpownPosition.transform.position.x, leftdustSpownPosition.transform.position.y, leftdustSpownPosition.transform.position.z), Quaternion.identity);
                Instantiate(dust, new Vector3(leftdustSpownPosition.transform.position.x, leftdustSpownPosition.transform.position.y, leftdustSpownPosition.transform.position.z), Quaternion.identity);
            }
            else if (nextMove == 1)
            {
                Instantiate(dust, new Vector3(rightdustSpownPosition.transform.position.x, rightdustSpownPosition.transform.position.y, rightdustSpownPosition.transform.position.z), Quaternion.identity);
                Instantiate(dust, new Vector3(rightdustSpownPosition.transform.position.x, rightdustSpownPosition.transform.position.y, rightdustSpownPosition.transform.position.z), Quaternion.identity);
            }
        }
        else
        {
            if (nextMove == -1)
            {
                Instantiate(dust, new Vector3(leftdustSpownPosition.transform.position.x, leftdustSpownPosition.transform.position.y, leftdustSpownPosition.transform.position.z), Quaternion.identity);
            }
            else if (nextMove == 1)
            {
                Instantiate(dust, new Vector3(rightdustSpownPosition.transform.position.x, rightdustSpownPosition.transform.position.y, rightdustSpownPosition.transform.position.z), Quaternion.identity);
            }
        }
        yield return new WaitForSeconds(0.6f);
        anim.SetBool("shoot", false);
        if (GiveRandomNumber() == 1)
        {
            anim.SetTrigger("red");
        }
        else if (GiveRandomNumber() == 2)
        {
            anim.SetTrigger("green");
        }
        else
        {
            anim.SetTrigger("blue");
        }
        Speed = 15.0f;
    }
}
