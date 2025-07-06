using UnityEngine;

public class MDC_WaterGunAttack : MonoBehaviour
{
    [Header("스킬 쿨타임")]
    [SerializeField] private float attackCooldown;
    [Header("총알이 나가는 위치(물총 플레이어 거의 바로 앞에 위치함)")]
    [SerializeField] private Transform firePoint;
    [Header("총알들")]
    [SerializeField] private GameObject[] waterballs;
    [Header("스킬 쓰는 시간 and 스킬 쓸 동안 멈추게 하기 위한 시간")]
    [SerializeField] private float StartSkilltime; // 스킬 쓰는 시간 and 스킬 쓸 동안 멈추게 하기 위한 시간
    public bool isStop_While_Using_The_Skill = false;
    private float CurrentSkillTimer; //현재 스킬 시간 0이하가 되면 다시 움직이게 끔
    private Animator anim;
    private MDC_WaterGunPlayerMove playerMovement;
    private float cooldownTimer = Mathf.Infinity;
    private Rigidbody2D body;
    public AudioSource Audio;
    public AudioClip GunAttackSound; // 물총 사운드

    private void Awake()
    {
        anim = GetComponent<Animator>();
        body = GetComponent<Rigidbody2D>();
        playerMovement = GetComponent<MDC_WaterGunPlayerMove>();
    }

    private void Update()
    {
        if ((GameManager.instance.isSkillBtn || Input.GetKeyDown(KeyCode.Z))
        && cooldownTimer > attackCooldown
        && playerMovement.canAttack()
        && !GameManager.instance.isBounciongTime)
        {
            GameManager.instance.isSkillBtn = false;
            Attack();
            isStop_While_Using_The_Skill = true;
            CurrentSkillTimer = StartSkilltime;
        }

        CurrentSkillTimer -= Time.deltaTime;
        if (CurrentSkillTimer <= 0)
            isStop_While_Using_The_Skill = false;

        if (cooldownTimer < attackCooldown)
            cooldownTimer += Time.deltaTime;
    }

    private void Attack()
    {
        Audio.clip = GunAttackSound;
        Audio.Play();
        anim.SetTrigger("attack");
        cooldownTimer = 0;

        waterballs[FindFireball()].transform.position = firePoint.position;
        waterballs[FindFireball()].GetComponent<MDC_WaterBullet>().SetDirection(Mathf.Sign(transform.localScale.x));
    }

    private int FindFireball()
    {
        for (int i = 0; i < waterballs.Length; i++)
        {
            if (!waterballs[i].activeInHierarchy)
                return i;
        }
        return 0;
    }
}