using System.Collections;
using UnityEngine;

public class MDC_ScissorsAttack : MonoBehaviour
{
    [SerializeField] private float attackCooldown; //스킬 쿨타임
    [SerializeField] private GameObject cutRange; //스킬 적용 범위
    [SerializeField] private float StartDashTime; // 스킬 쓰는 시간 and 스킬 쓸 동안 멈추게 하기 위한 시간
    public bool isDashing = false;
    private float CurrentDashTimer;
    private Animator anim;
    private Rigidbody2D body;
    private MDC_ScissorsPlayerMove playerMovement;
    private float cooldownTimer = Mathf.Infinity; //스킬 쿨타임 관리 변수 초기값은 infinity
    float _speed; //스킬 쓸 때 멈추게하고 스킬을 다 쓰면 움직이게 만들기 위한 속도 초기값을 담는 변수
    float _jumpPower; //스킬 쓸 때 멈추게하고 스킬을 다 쓰면 움직이게 만들기 위한 점프 초기값을 담는 변수
    public AudioSource Audio;
    public AudioClip ScissorsAttackSound; // 가위 사운드

    private void Awake()
    {
        anim = GetComponent<Animator>();
        body = GetComponent<Rigidbody2D>();
        playerMovement = this.gameObject.GetComponent<MDC_ScissorsPlayerMove>();
        _speed = playerMovement.speed;
        _jumpPower = playerMovement.jumpPower;
    }

    private void Update()
    {
        if ((GameManager.instance.isSkillBtn || Input.GetKeyDown(KeyCode.Z))
        && cooldownTimer > attackCooldown
        && playerMovement.canAttack()
        && !GameManager.instance.isBounciongTime) //z키를 누르고 쿨타임이 끝나고 어택할수 있는(벽에 붙어있지 않는) 상황이라면
        {
            Audio.clip = ScissorsAttackSound;
            Audio.Play();
            GameManager.instance.isSkillBtn = false;
            Attack(); //어택 애니메이션과 함께 스킬 범위 콜라이더 나오게 함

            isDashing = true;
            CurrentDashTimer = StartDashTime;
            StartCoroutine("playerstop"); //돌진하기 전 플레이어 이동값 없애기
        }

        CurrentDashTimer -= Time.deltaTime;
        if (CurrentDashTimer <= 0)
            isDashing = false;

        if (this.transform.eulerAngles == Vector3.zero) //대쉬하고 각이 변할때를 대비해서 각을 초기화를 해준다
            transform.rotation = Quaternion.Euler(0, 0, 0);

        //스킬 쓴 다음 쿨타임
        if (cooldownTimer <= attackCooldown)
        {
            cooldownTimer += Time.deltaTime;
        }

    }
    private void Attack()
    {
        anim.SetTrigger("attack");
        cooldownTimer = 0;

        cutRange.GetComponent<MDC_Cut>().OnActiveCut();
    }
    IEnumerator playerstop()
    {
        body.velocity = Vector2.zero;
        playerMovement.speed = 0;
        playerMovement.jumpPower = 0;
        playerMovement.horizontalInput = 0;
        yield return new WaitForSeconds(StartDashTime);
        playerMovement.speed = _speed;
        playerMovement.jumpPower = _jumpPower;
    }

    public void offCutObject()
    {
        cutRange.GetComponent<MDC_Cut>().OffActiveCut();
    }
}
