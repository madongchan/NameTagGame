using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MDC_ColorPlayerMove : MonoBehaviour
{
    private MDC_ColorChage playerChange;
    public float speed;
    public float jumpPower;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask platformLayer;
    [SerializeField] private LayerMask wallLayer;
    private Rigidbody2D body;
    private Animator anim;
    private BoxCollider2D boxCollider;
    private float wallJumpCooldown;
    [HideInInspector] public float horizontalInput;
    [HideInInspector] public int jumpCount;
    [HideInInspector] public bool jumpDelay = false;
    private bool stopTime = false;//??�필???�리�?기�? ?�등?�서 ?�일 변???�마??
    private bool iscolorwallAllow;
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
        playerChange = this.gameObject.GetComponent<MDC_ColorChage>();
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

        if (playerChange.isStop_While_Using_The_Skill || stopTime)
        {
            body.velocity = Vector2.zero;
        }
        //공격 받으�??�단 ?�히�? 무적 ?�간?�는 ?�기지 ?�게 ??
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

        //?바람 보스 ?�테?��? ?�도 ?�리�?
        if (SceneManager.GetActiveScene().name == "Stage2_Boss" && !MDC_WindBoss.isTired)
        {
            slowspeed = 0.8f;
        }
        else
        {
            slowspeed = 1f;
        }

        //??�깔 �?
        if (!MDC_PlayerModToggle.isOriginal && onWall() && iscolorwallAllow)
        {
            body.gravityScale = 0;
            body.velocity = Vector2.zero;
            anim.SetBool("stick", true);
        }
        else
        {
            body.gravityScale = 7;
            anim.SetBool("stick", false);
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
        //*?�건 ?��??�에???�도 ?�리�??�는 거임
        if (other.gameObject.CompareTag("redswape") && playerChange.colorTurnNum == 1)
        {
            GameManager.instance.isEqualColor = true;
            slowspeed = 1f;
            slowjumpPower = 1f;
        }
        else if (other.gameObject.CompareTag("greenswape") && playerChange.colorTurnNum == 2)
        {
            GameManager.instance.isEqualColor = true;
            slowspeed = 1f;
            slowjumpPower = 1f;
        }
        else if (other.gameObject.CompareTag("blueswape") && playerChange.colorTurnNum == 3)
        {
            GameManager.instance.isEqualColor = true;
            slowspeed = 1f;
            slowjumpPower = 1f;
        }
        else if (other.gameObject.CompareTag("redswape")
        || other.gameObject.CompareTag("greenswape")
        || other.gameObject.CompareTag("blueswape"))
        {
            GameManager.instance.isEqualColor = false;
            slowspeed = 0.1f;
            slowjumpPower = 0f;
        }
        //?�리케?�에 빠져?�는 모습
        if (other.gameObject.CompareTag("Hurricane"))
        {
            // ??컴포?�트가 부착된 게임 ?�브?�트??콜라?�더?� 충돌??게임 ?�브?�트 가?�오�?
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
    private void OnCollisionEnter2D(Collision2D other)
    {
        //*?�건 ?�깔벽에 붙는 거임
        if (other.collider.gameObject.CompareTag("redwall") && playerChange.colorTurnNum == 1)
        {
            iscolorwallAllow = true;
        }
        else if (other.collider.gameObject.CompareTag("greenwall") && playerChange.colorTurnNum == 2)
        {
            iscolorwallAllow = true;
        }
        else if (other.collider.gameObject.CompareTag("bluewall") && playerChange.colorTurnNum == 3)
        {
            iscolorwallAllow = true;
        }
        else
        {
            iscolorwallAllow = false;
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
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, new Vector2(transform.localScale.x, 0), 1f, wallLayer);
        return raycastHit.collider != null;
    }

    public bool canColorChnage()
    {
        return (!onWall() && (isGrounded() || isPlatformed()));
    }

    void exitA4()
    {
        // n�????�도 ?�래?��?
        slowjumpPower = 1f;
        slowspeed = 1f;
    }
}
