using System.Collections;
using UnityEngine;

public class MDC_ColorChage : MonoBehaviour
{
    [SerializeField] private float colorChageTimeCooldown; //?�킬 ?�는 ?�간 + 쿨�???값을 ??줘야 ??
    [SerializeField] private float StartSkilltime; // ?�킬 ?�는 ?�간 and ?�킬 ???�안 멈추�??�기 ?�한 ?�간
    public bool isStop_While_Using_The_Skill = false;
    private float CurrentSkillTimer; //?�재 ?�킬 ?�간 0?�하가 ?�면 ?�시 ?�직이�???
    private SpriteRenderer spriteRenderer;
    private Animator anim;
    private MDC_ColorPlayerMove playerMovement;
    public int colorTurnNum;
    private float cooldownTimer = Mathf.Infinity;
    public static bool firstolorPlayertoChanger;
    public AudioSource Audio;
    public AudioClip ColorChangeSound; // 색깔 사운드

    private void Awake()
    {
        spriteRenderer = this.gameObject.GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        playerMovement = GetComponent<MDC_ColorPlayerMove>();
    }

    private void Start()
    {
        spriteRenderer.color = Color.white;
        colorTurnNum = 0;
        firstolorPlayertoChanger = true;
    }

    private void Update()
    {
        if (!MDC_PlayerModToggle.isOriginal)
        {
            if (firstolorPlayertoChanger)
            {
                colorTurnNum = 1;
                isStop_While_Using_The_Skill = true;
                CurrentSkillTimer = StartSkilltime;
                StartCoroutine(ColorRed());
                StartCoroutine(SkillStopTimer());
            }
        }
        //TODO 공격 받�? ?�니메이??중에???�킬 �??�게 ??
        if (!GameManager.instance.isBounciongTime)
        {
            ColorChager();
        }
        if (GameManager.instance.isInvincibilityTime)// 무적?�간???�고
        {
            if (GameManager.instance.hp >= 1)//체력???�칸 ?�았????공격 받으�?죽으?�까 목숨??2개일 ??까�?�?깜빡깜빡
            {
                //Debug.Log("무적!");
                StartCoroutine("InvincibilityTime");
            }
        }
        if (colorTurnNum == 0)//하얀색이면
        {
            spriteRenderer.color = Color.white;
        }
    }
    private void ColorChager()
    {
        //물총,부�??�깔 모두 Z???�르�??? ?�에?�만 ?�칠??
        if ((GameManager.instance.isSkillBtn || Input.GetKeyDown(KeyCode.Z))
        && !MDC_PlayerModToggle.isOriginal
        && cooldownTimer > colorChageTimeCooldown
        && playerMovement.canColorChnage()
        && !GameManager.instance.isBounciongTime)
        {
            Audio.clip = ColorChangeSound;
            Audio.Play();
            GameManager.instance.isSkillBtn = false;
            colorTurnNum++;
            isStop_While_Using_The_Skill = true;
            CurrentSkillTimer = StartSkilltime;
            switch (colorTurnNum)
            {
                case 2:
                    StartCoroutine(ColorGreen());
                    break;
                case 3:
                    StartCoroutine(ColorBlue());
                    break;
                default:
                    StartCoroutine(ColorRed());
                    colorTurnNum = 1;
                    break;
            }
            cooldownTimer = 0;
        }

        CurrentSkillTimer -= Time.deltaTime;
        if (CurrentSkillTimer <= 0)
            isStop_While_Using_The_Skill = false;

        if (cooldownTimer < colorChageTimeCooldown)
        {
            cooldownTimer += Time.deltaTime;
        }
    }
    IEnumerator InvincibilityTime()
    {
        while (GameManager.instance.isInvincibilityTime)
        {
            //Alpha Effect
            yield return new WaitForSeconds(0.15f);
            switch (colorTurnNum)
            {
                case 1:
                    spriteRenderer.color = new Color32(255, 0, 0, 90);
                    break;
                case 2:
                    spriteRenderer.color = new Color32(0, 255, 0, 90);
                    break;
                case 3:
                    spriteRenderer.color = new Color32(0, 0, 255, 90);
                    break;
                default:
                    spriteRenderer.color = new Color32(255, 255, 255, 90);
                    break;
            }
            yield return new WaitForSeconds(0.15f);
            switch (colorTurnNum)
            {
                case 1:
                    spriteRenderer.color = new Color32(255, 0, 0, 180);
                    break;
                case 2:
                    spriteRenderer.color = new Color32(0, 255, 0, 180);
                    break;
                case 3:
                    spriteRenderer.color = new Color32(0, 0, 255, 180);
                    break;
                default:
                    spriteRenderer.color = new Color32(255, 255, 255, 180);
                    break;
            }
        }
        //Alpha Effect End
        switch (colorTurnNum)
        {
            case 1:
                spriteRenderer.color = new Color32(255, 0, 0, 255);
                break;
            case 2:
                spriteRenderer.color = new Color32(0, 255, 0, 255);
                break;
            case 3:
                spriteRenderer.color = new Color32(0, 0, 255, 255);
                break;
            default:
                spriteRenderer.color = new Color32(255, 255, 255, 255);
                break;
        }
        yield return null;
    }
    IEnumerator ColorRed()
    {
        spriteRenderer.color = Color.white;
        anim.SetTrigger("coloring_red");
        yield return new WaitForSeconds(StartSkilltime);
        spriteRenderer.color = Color.red;
    }
    IEnumerator ColorGreen()
    {
        spriteRenderer.color = Color.white;
        anim.SetTrigger("coloring_green");
        yield return new WaitForSeconds(StartSkilltime);
        spriteRenderer.color = Color.green;
    }
    IEnumerator ColorBlue()
    {
        spriteRenderer.color = Color.white;
        anim.SetTrigger("coloring_blue");
        yield return new WaitForSeconds(StartSkilltime);
        spriteRenderer.color = Color.blue;
    }
    IEnumerator SkillStopTimer()
    {
        CurrentSkillTimer -= Time.deltaTime;
        if (CurrentSkillTimer <= 0)
            isStop_While_Using_The_Skill = false;

        yield return null;
        firstolorPlayertoChanger = false;
    }


}