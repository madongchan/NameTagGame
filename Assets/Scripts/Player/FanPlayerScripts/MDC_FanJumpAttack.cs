using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MDC_FanJumpAttack : MonoBehaviour
{
    private Animator anim;
    [SerializeField] private GameObject FanJumpAttackRange;
    private MDC_FanPlayerMove playerMovement;
    private MDC_FanAttack sharingAttackCooldown;
    private float cooldownTimer = Mathf.Infinity;
    RaycastHit2D hit;
    public bool jumpDownAttack = false;
    public AudioSource Audio;
    public AudioClip FanJumpAttackSound; // 부채점프공격 사운드


    private void Awake()
    {
        anim = GetComponent<Animator>();
        playerMovement = GetComponent<MDC_FanPlayerMove>();
        sharingAttackCooldown = GetComponent<MDC_FanAttack>();
    }
    private void Update()
    {
        if ((GameManager.instance.isSkillBtn || Input.GetKeyDown(KeyCode.Z))
        && cooldownTimer > sharingAttackCooldown.attackCooldown
        && playerMovement.canJumpAttack()
        && !GameManager.instance.isBounciongTime)
        {
            if (!Audio.isPlaying)
            {
                Audio.clip = FanJumpAttackSound;
                Audio.Play();
            }
            GameManager.instance.isSkillBtn = false;
            JumpAttack();
            jumpDownAttack = true;
        }
        if (cooldownTimer < sharingAttackCooldown.attackCooldown)
        {
            cooldownTimer += Time.deltaTime;
        }
    }

    private void JumpAttack()
    {
        anim.SetBool("jump_attack", true);
        cooldownTimer = 0;

        FanJumpAttackRange.GetComponent<MDC_JumpRange>().OnActiveJumpAttackRange();
    }
    void OnCollisionEnter2D(Collision2D collisionInfo)
    {
        jumpDownAttack = false;
        anim.SetBool("jump_attack", false);

        FanJumpAttackRange.GetComponent<MDC_JumpRange>().OffActiveJumpAttackRange();
    }
}
