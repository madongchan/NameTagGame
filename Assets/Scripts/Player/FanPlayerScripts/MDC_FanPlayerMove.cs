using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MDC_FanPlayerMove : MonoBehaviour
{
    private Vector3 holePosition = new Vector3(9.1f, 8f, 0);
    private MDC_FanAttack playerFanAttack;
    private MDC_FanJumpAttack playerFanJumpAttack;
    public float speed;
    public float jumpPower;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask platformLayer;
    [SerializeField] private LayerMask wallLayer;
    //[SerializeField] private float knockbackPower;
    private Rigidbody2D body;
    private Animator anim;
    private BoxCollider2D boxCollider;
    private float wallJumpCooldown;
    [HideInInspector] public float horizontalInput;
    [HideInInspector] public int jumpCount;
    [HideInInspector] public bool jumpDelay = false;
    private bool stopTime = false;//?연필에 눌리고 기타 등등에서 쓰일 변수 아마도?
    private float slowspeed = 1f;
    private float slowjumpPower = 1f;
    public AudioSource RunAudio;
    public AudioSource JumpAudio;
    public AudioClip JumpSonud; //플레이어 점프 사운드
    public AudioClip RunSound; // 플레이어 걷는 사운드

    public GoalOfAllYJ isGoal;
    public GameObject scoreT;

    private void Awake()
    {
        playerFanAttack = GetComponent<MDC_FanAttack>();
        playerFanJumpAttack = GetComponent<MDC_FanJumpAttack>();
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void Start()
    {
        jumpCount = 2;
    }

    private void Update()
    {
        //sound
        if (isGoal.isGoal)
            RunAudio.Stop();

        if ((isGrounded() || isPlatformed())) //Make a sound when you move on the ground
        {
            if (!RunAudio.isPlaying)
            {
                if (body.velocity.x < 7f && body.velocity.x > -7f)
                {
                    RunAudio.Stop();
                }
                else
                {
                    RunAudio.clip = RunSound;
                    RunAudio.Play();

                    if (scoreT.activeSelf)
                        RunAudio.Stop();
                }
            }
        }
        else
        {
            RunAudio.Stop();
        }
        if ((Input.GetKey(KeyCode.Space) || GameManager.instance.isJumpBtn == true) && !GameManager.instance.isBounciongTime && jumpCount == 1)
        {
            if (!JumpAudio.isPlaying)
            {
                JumpAudio.clip = JumpSonud;
                JumpAudio.Play();
            }
        }
        //체력 체크
        if (GameManager.instance.hp == 0)
        {
            if (!GameManager.instance.isDie)
            {
                Die();
                return;
            }
        }

        //?�프 로직 부�?//?�페?�스바나 ?�기지 ?�을 ???�프 ?????�음
        if ((Input.GetKey(KeyCode.Space) || GameManager.instance.isJumpBtn == true) && !GameManager.instance.isBounciongTime)
        {

            if (GameManager.instance.hp == 0)
                return;

            Jump();
        }
        if ((isGrounded() || isPlatformed()) && jumpDelay == true)
        {
            jumpCount = 2;
        }

        //?�에 붙어?�으�?마찰?�을 10?�로 주고 공중???�있?�면 0?�로
        if (body.velocity.y == 0)
            body.drag = 10;
        else
            body.drag = 0;
    }

    void FixedUpdate()
    {
        if (GameManager.instance.hp == 0)
            return;
        //실외기 보스 구멍 안으로 걸어가는 씬
        if (SceneManager.GetActiveScene().name == "bos_Stage2" && ButtonOpen.isStun && BossHoleCon.isOut)
        {
            GameManager.instance.isBounciongTime = false;
            transform.position = Vector3.Lerp(transform.position, holePosition, 0.05f);
            transform.localScale = Vector3.one;
            anim.SetBool("run", true);
        }
        else if (playerFanAttack.isStop_While_Using_The_Skill || stopTime)
        {
            body.velocity = Vector2.zero;
        }
        else if (playerFanJumpAttack.jumpDownAttack)
        {
            body.velocity = Vector2.down * jumpPower;
        }
        else if (GameManager.instance.isBounciongTime)
        {
            //Hurt Motion
            anim.SetTrigger("hurt");
            //Bouncing
            body.velocity = Vector2.zero;
            Vector2 attackedVelocity = new Vector2(0, -10f);
            body.AddForce(attackedVelocity, ForceMode2D.Impulse);
        }
        else
        {
            horizontalInput = Input.GetAxisRaw("Horizontal");

            if (GameManager.instance.isRightBtn == true || horizontalInput > 0.01f)
                transform.localScale = Vector3.one;
            else if (GameManager.instance.isLeftBtn == true || horizontalInput < -0.01f)
                transform.localScale = new Vector3(-1, 1, 1);

            anim.SetBool("run", horizontalInput != 0 || GameManager.instance.isLeftBtn == true || GameManager.instance.isRightBtn == true);
            anim.SetBool("grounded", isGrounded() || isPlatformed());

            if (GameManager.instance.isLeftBtn == true || horizontalInput < -0.01f)
                body.velocity = new Vector2(-1 * speed * slowspeed, body.velocity.y);
            if (GameManager.instance.isRightBtn == true || horizontalInput > 0.01f)
                body.velocity = new Vector2(speed * slowspeed, body.velocity.y);

        }

        //?바람 보스 스테이지 속도 느리게
        if (SceneManager.GetActiveScene().name == "Stage2_Boss" && !MDC_WindBoss.isTired)
        {
            slowspeed = 0.8f;
        }
        else
        {
            slowspeed = 1f;
        }
    }

    private void Jump()
    {
        if (jumpCount != 0)
        {
            jumpCount -= 1;
            jumpDelay = false;
            GameManager.instance.isJumpBtn = false;
            body.velocity = new Vector2(body.velocity.x, jumpPower * slowjumpPower);
            anim.SetTrigger("jump");
            StartCoroutine("JumpDelay");
        }
    }
    IEnumerator JumpDelay()
    {
        yield return new WaitForSeconds(0.3f);
        jumpDelay = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Pencil")
        {
            //체력-1
            anim.SetTrigger("pressed");
            stopTime = true;
            GameManager.instance.isBounciongTime = true;
            StartCoroutine("StopTime_to_false");
        }
        if (other.gameObject.tag == "Bubble")
        {
            anim.SetTrigger("slip");
        }
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        //*이건 딱풀늪에서 속도 느리게 하는 거임
        if (other.gameObject.CompareTag("redswape")
        || other.gameObject.CompareTag("greenswape")
        || other.gameObject.CompareTag("blueswape"))
        {
            GameManager.instance.isEqualColor = false;
            slowspeed = 0.1f;
            slowjumpPower = 0f;
        }
        //허리케인에 빠져드는 모습
        if (other.gameObject.CompareTag("Hurricane"))
        {
            // 이 컴포넌트가 부착된 게임 오브젝트의 콜라이더와 충돌한 게임 오브젝트 가져오기
            //Debug.Log(other.gameObject.transform.position);
            transform.position = Vector3.Lerp(transform.position, other.gameObject.transform.position, 0.05f);
            slowspeed = 0.4f;
            slowjumpPower = 0f;
        }
        //아스팥트
        if (other.gameObject.CompareTag("Asphalt"))
        {
            anim.SetBool("run", true);
            slowjumpPower = 0f;
        }
        if (other.gameObject.CompareTag("Ground"))
        {
            slowjumpPower = 1f;
        }
        // A4 아이템과 충돌하면 안 움직이는것 처럼
        if (other.gameObject.CompareTag("a4BoxItem"))
        {
            slowspeed = 0.01f;
            slowjumpPower = 0f;
            Invoke("exitA4", 2f);
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("redswape")
        || other.gameObject.CompareTag("greenswape")
        || other.gameObject.CompareTag("blueswape"))
        {
            slowspeed = 1f;
            slowjumpPower = 1f;
        }
        if (other.gameObject.CompareTag("Hurricane"))
        {
            slowspeed = 1f;
            slowjumpPower = 1f;
        }
        if (other.gameObject.CompareTag("Asphalt"))
        {
            slowjumpPower = 1f;
        }
    }
    IEnumerator StopTime_to_false()
    {
        yield return new WaitForSeconds(1.0f);
        GameManager.instance.isBounciongTime = false;
        stopTime = false;
    }
    private void Die()
    {
        //Die Flag On
        GameManager.instance.isDie = true;
        //Align Velocity
        body.velocity = Vector2.zero;
        //Die Animation
        anim.SetTrigger("die");
        //Die Bouncing
        Vector2 dieVelocity = new Vector2(0, 10f);
        body.AddForce(dieVelocity, ForceMode2D.Impulse);
    }
    private bool isGrounded()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, Vector2.down, 0.1f, groundLayer);
        return raycastHit.collider != null;
    }

    private bool isPlatformed()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, Vector2.down, 0.1f, platformLayer);
        return raycastHit.collider != null;
    }

    private bool onWall()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, new Vector2(transform.localScale.x, 0), 0.1f, wallLayer);
        return raycastHit.collider != null;
    }
    public bool canWindAttack()
    {
        return (!onWall() && (isGrounded() || isPlatformed()));
    }

    public bool canJumpAttack()
    {
        return (!onWall() && !isGrounded() && !isPlatformed() && jumpCount < 2);
    }
    void exitA4()
    {
        // n초 후 속도 원래대로
        slowjumpPower = 1f;
        slowspeed = 1f;
    }
}