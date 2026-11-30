using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class playerController : MonoBehaviour
{
    public AudioClip jumpSound;   // ✅ 跳跃音效
    private AudioSource audioSource;   // ✅ 音频播放器
    private Rigidbody2D CB2D;
    private bool isGrounded = true;
    private float coyoteTimerCounter;
    private bool jumpIsPressed = false;
    private BoxCollider2D groundChecker;
    private int jumpstate = 0;
    public bool CanMove = true;
    public bool isDead = false;
    private FadeManager fadeManager;
    private LagDash lagDash;

    public float speed = 5f;
    public float jumpForce = 10f;
    public float coyoteTimer = 0.2f;
    public float groundCheckOffTimer = 0.1f;

    [Header("Jump Feel Tuning (跳跃手感调优)")]
    public float jumpCutMultiplier = 0.5f;
    public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 2f;

    [Header("手感参数")]
    public float jumpBufferTime = 0.12f;

    [Header("蹬墙缓降（单射线版，零接线）")]
    public float wallSlideSpeed = 1.5f;
    public float wallPushAway = 0.3f;
    public LayerMask wallLayer;

    [Header("扫掠截断（实心墙才挡冲刺）")]
    public LayerMask solidWallLayer;

    [Header("防卡死（保险丝，正常情况下永不触发）")]
    public LayerMask solidLayer;
    public float pushStep = 0.1f;
    public float minPenetration = 0.05f;

    private bool isTouchingWall;
    private float wallSide;
    private bool huggingWall;
    private bool iswallsliding;
    private float jumpBufferCounter = 0f;

    public enum PlayerState
    {
        Idle,
        Run,
        Jump,
        RunJump,
        Dying
    }
    public PlayerState currentState = PlayerState.Idle;
    public Animator PlayerAnim;

    void OnEnable()
    {
        LagDash.OnLagStateChanged += HandleLag;
    }

    void OnDisable()
    {
        LagDash.OnLagStateChanged -= HandleLag;
    }

    void Start()
    {
        var _ = GameManager.Instance;
        fadeManager = FadeManager.Instance;
        if (fadeManager == null)
            Debug.LogError("找不到 FadeManager！死亡重生会失效！");
        PlayerAnim = GetComponent<Animator>();

        // ✅ 获取或添加 AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) 
            audioSource = gameObject.AddComponent<AudioSource>();

        CB2D = GetComponent<Rigidbody2D>();
        if (CB2D == null) CB2D = gameObject.AddComponent<Rigidbody2D>();

        Transform gc = transform.Find("groundChecker");
        if (gc != null) groundChecker = gc.GetComponent<BoxCollider2D>();
        if (groundChecker == null)
            Debug.LogError("找不到名为 groundChecker 的子物体！IsGrounded 会失效！");

        lagDash = GetComponent<LagDash>();
        if (lagDash == null)
            Debug.LogError("找不到 LagDash！防卡死推回预算将无法计算！");
    }

    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        if (isGrounded) jumpstate = 0;

        if (jumpBufferCounter > 0f)
            jumpBufferCounter -= Time.deltaTime;

        if (Input.GetKeyUp(KeyCode.Space))
        {
            if (CanMove && !isDead && CB2D.velocity.y > 0f)
            {
                CB2D.velocity = new Vector2(CB2D.velocity.x, CB2D.velocity.y * jumpCutMultiplier);
            }
        }

        if (CanMove && !isDead)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (coyoteTimerCounter > 0f && jumpstate == 0)
                {
                    jumpIsPressed = true;
                    jumpstate = 1;
                }
                else
                {
                    jumpBufferCounter = jumpBufferTime;
                }
            }

            if (isGrounded && jumpBufferCounter > 0f)
            {
                jumpIsPressed = true;
                jumpstate = 1;
                coyoteTimerCounter = coyoteTimer;
                jumpBufferCounter = 0f;
            }

            IsGrounded();
            CheckWall(horizontalInput);

            huggingWall = isTouchingWall;
            iswallsliding = huggingWall && CB2D.velocity.y < 0;
        }
    }

    void FixedUpdate()
    {
        if (CanMove && !isDead)
        {
            CoyoteJump();
            Moving();
        }
    }

    void Moving()
    {
        float horizontalInput = Input.GetAxis("Horizontal");

        float movex = huggingWall ? 0f : horizontalInput * speed;
        CB2D.velocity = new Vector2(movex, CB2D.velocity.y);

        if (jumpIsPressed && coyoteTimerCounter > 0f)
        {
            CB2D.velocity = new Vector2(CB2D.velocity.x, jumpForce);
            coyoteTimerCounter = 0f;
            jumpIsPressed = false;
            groundCheckOffTimer = 0.1f;
            
            // ✅ 播放跳跃音效
            if (jumpSound != null && audioSource != null)
                audioSource.PlayOneShot(jumpSound);
        }

        if (CB2D.velocity.y < 0)
        {
            CB2D.gravityScale = fallMultiplier;
        }
        else if (CB2D.velocity.y > 0 && !Input.GetKey(KeyCode.Space))
        {
            CB2D.gravityScale = lowJumpMultiplier;
        }
        else
        {
            CB2D.gravityScale = 1f;
        }

        if (huggingWall)
        {
            float awayDir = -wallSide;
            float slideY = iswallsliding
                ? Mathf.Max(CB2D.velocity.y, -wallSlideSpeed)
                : CB2D.velocity.y;
            CB2D.velocity = new Vector2(awayDir * wallPushAway, slideY);
        }

        if (isDead)
        {
            return;
        }
        else
        {
            PlayerState newstate;
            if (!isGrounded)
            {
                if (Mathf.Abs(horizontalInput) > 0.1f) newstate = PlayerState.RunJump;
                else newstate = PlayerState.Jump;
            }
            else
            {
                if (Mathf.Abs(horizontalInput) > 0.1f) newstate = PlayerState.Run;
                else newstate = PlayerState.Idle;
            }

            if (newstate != currentState)
            {
                currentState = newstate;
                PlayAnimation(currentState);
            }
        }

        if (Mathf.Abs(horizontalInput) > 0.1f)
        {
            GetComponent<SpriteRenderer>().flipX = horizontalInput < 0;
        }
    }

    void CoyoteJump()
    {
        if (isGrounded)
        {
            coyoteTimerCounter = coyoteTimer;
        }
        else
        {
            coyoteTimerCounter -= Time.fixedDeltaTime;
        }
    }

    public void PlayAnimation(PlayerState state)
    {
        switch (state)
        {
            case PlayerState.Idle:      PlayerAnim.Play("playerIdle Animation"); break;
            case PlayerState.Run:       PlayerAnim.Play("PlayerMoving Animation"); break;
            case PlayerState.Jump:      PlayerAnim.Play("PlayerIdleJump Animation"); break;
            case PlayerState.RunJump:   PlayerAnim.Play("PlayerMoveJump Animation"); break;
            case PlayerState.Dying:     PlayerAnim.Play("DyingAnimation"); break;
        }
    }

    void IsGrounded()
    {
        if (groundCheckOffTimer > 0f)
        {
            groundCheckOffTimer -= Time.deltaTime;
            isGrounded = false;
            return;
        }
        if (groundChecker != null)
        {
            isGrounded = groundChecker.IsTouchingLayers(LayerMask.GetMask("Ground"));
        }
    }

    void CheckWall(float inputX)
    {
        isTouchingWall = false;
        wallSide = 0f;

        if (isGrounded || Mathf.Abs(inputX) < 0.1f) return;

        float dist = GetComponent<Collider2D>().bounds.extents.x + 0.15f;
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            Vector2.right * Mathf.Sign(inputX),
            dist,
            wallLayer);

        if (hit.collider != null)
        {
            isTouchingWall = true;
            wallSide = Mathf.Sign(inputX);
        }
    }

    public void ResolveStuck(Vector2 dashDir)
    {
        Collider2D myCol = GetComponent<Collider2D>();
        Vector2 back = -dashDir.normalized;
        int maxPasses = Mathf.CeilToInt((lagDash.dashMaxDist + 0.5f) / pushStep);

        for (int i = 0; i < maxPasses; i++)
        {
            Vector2 size = myCol.bounds.size;
            Collider2D[] hits = Physics2D.OverlapBoxAll(CB2D.position, size, 0f, solidLayer);

            bool anyOverlap = false;
            foreach (var hit in hits)
            {
                if (hit == myCol || hit.isTrigger) continue;
                if (hit.attachedRigidbody == CB2D) continue;

                ColliderDistance2D dist = myCol.Distance(hit);
                if (dist.isOverlapped && dist.distance < -minPenetration)
                {
                    CB2D.position += back * pushStep;
                    anyOverlap = true;
                    break;
                }
            }

            if (!anyOverlap) break;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = isTouchingWall ? Color.green : Color.red;
        float inputX = Input.GetAxis("Horizontal");
        if (Mathf.Abs(inputX) > 0.1f)
        {
            float dist = GetComponent<Collider2D>().bounds.extents.x + 0.15f;
            Gizmos.DrawRay(transform.position, Vector2.right * inputX * dist);
        }
    }

    void HandleLag(bool isLagging)
    {
        if (isLagging)
        {
            CB2D.velocity = Vector2.zero;
            CB2D.gravityScale = 0f;
            CanMove = false;
        }
        else
        {
            CanMove = true;
            CB2D.gravityScale = 1f;
        }
    }

    public void ExecuteTeleport(float direction, float distance)
    {
        Vector2 dir = new Vector2(direction, 0f);
        Collider2D myCol = GetComponent<Collider2D>();

        RaycastHit2D hit = Physics2D.BoxCast(
            CB2D.position, myCol.bounds.size, 0f,
            dir, distance, solidWallLayer);

        if (hit.collider != null)
            distance = Mathf.Max(hit.distance - 0.05f, 0f);

        Vector2 targetPos = CB2D.position + dir * distance;
        CB2D.velocity = Vector2.zero;
        CB2D.position = targetPos;
        CB2D.gravityScale = 1f;

        ResolveStuck(dir);
    }

    public void _on_Player_Touch_Enemy()
    {
        Debug.Log("Player Touched Enemy");
        Die();
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        CB2D.velocity = Vector2.zero;
        CB2D.bodyType = RigidbodyType2D.Kinematic;
        GetComponent<Collider2D>().enabled = false;

        currentState = PlayerState.Dying;
        PlayAnimation(currentState);

        if (FadeManager.Instance != null)
        {
            FadeManager.Instance.PlayerDieAndRespawn(this);
        }
    }
}