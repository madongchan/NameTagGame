using UnityEngine;

public class MDC_FanAttack : MonoBehaviour
{
    public float attackCooldown;
    [SerializeField] private GameObject windRange;
    [SerializeField] private float StartSkilltime;
    [HideInInspector]
    public bool isStop_While_Using_The_Skill = false;
    private float CurrentSkillTimer;
    private Animator anim;
    private MDC_FanPlayerMove playerMovement;
    private float cooldownTimer = Mathf.Infinity;
    public AudioSource Audio;
    public AudioClip FanAttackSound1; // 부채공격 사운드1
    public AudioClip FanAttackSound2; // 부채공격 사운드2

    private void Awake()
    {
        anim = GetComponent<Animator>();
        playerMovement = this.gameObject.GetComponent<MDC_FanPlayerMove>();
    }

    private void Update()
    {
        if ((GameManager.instance.isSkillBtn || Input.GetKeyDown(KeyCode.Z))
        && cooldownTimer > attackCooldown
        && playerMovement.canWindAttack()
        && playerMovement.jumpCount == 2
        && !GameManager.instance.isBounciongTime)
        {
            if (Random.Range(0, 2) == 0)
            {
                Audio.clip = FanAttackSound1;
            }
            else
            {
                Audio.clip = FanAttackSound2;
            }
            Audio.Play();
            GameManager.instance.isSkillBtn = false;
            Attack();
            //Debug.Log("바람 불기!");
            isStop_While_Using_The_Skill = true;
            CurrentSkillTimer = StartSkilltime;
        }

        CurrentSkillTimer -= Time.deltaTime;
        if (CurrentSkillTimer <= 0)
            isStop_While_Using_The_Skill = false;

        if (cooldownTimer < attackCooldown)
        {
            cooldownTimer += Time.deltaTime;
        }

    }

    private void Attack()
    {
        anim.SetTrigger("wind_attack");
        cooldownTimer = 0;

        windRange.GetComponent<MDC_Wind>().OnActiveWind();
    }

    void SkillTIme()
    {
        GameManager.instance.isSkillBtn = false;
    }
}
