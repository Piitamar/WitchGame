using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    //movement
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private PolygonCollider2D walkableArea;
    private Vector2 moveInput;
    private Vector2 basePosition;

    //jump
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private float jumpDuration = 0.4f;
    private bool isJumping = false;
    private float jumpTimer = 0f;
    private float currentJumpOffset = 0f;

    // References
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer sr;

    //death
    [SerializeField] private Health health;

    //attack settings
    [SerializeField] private float attackCooldown = 0f;
    private float nextAttackTime = 0f;
    public event Action OnAttack;

    private void OnEnable()
    {
        health.DeathEvent += HandleDeath;
    }

    private void OnDisable()
    {
        health.DeathEvent -= HandleDeath;
    }

    private void HandleDeath()
    {
        Debug.Log("Player died!");
        Destroy(gameObject);
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        basePosition = rb.position;

        // fps
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 30;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void onJump(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed || isJumping) return;

        animator.SetTrigger("jump");
        isJumping = true;
        jumpTimer = 0f;
    }

    public void onCast(InputAction.CallbackContext ctx)
    {
        //if (!ctx.performed) return;
        Debug.Log("Is Dead: " + health.isDead);
        if (health.isDead) return;
        if (Time.time < nextAttackTime) return;

        //animator.SetTrigger("cast");

        nextAttackTime = Time.time + attackCooldown;
        OnAttack?.Invoke();
    }

    public void CastEvent()
    {
        OnAttack?.Invoke();
    }

    private void FixedUpdate()
    {
        // 1. Tính vị trí chân mới và kiểm tra vùng đi được
        Vector2 nextPosition = basePosition + moveInput.normalized * moveSpeed * Time.fixedDeltaTime;

        if (walkableArea == null || walkableArea.OverlapPoint(nextPosition))
        {
            basePosition = nextPosition;
        }

        // 2. Tính độ cao nhảy (parabol lên rồi hạ về 0)
        if (isJumping)
        {
            jumpTimer += Time.fixedDeltaTime;
            float t = Mathf.Clamp01(jumpTimer / jumpDuration);
            currentJumpOffset = 4f * t * (1f - t) * jumpHeight;

            if (t >= 1f)
            {
                currentJumpOffset = 0f;
                isJumping = false;
            }
        }

        // 3. Áp dụng vị trí chân + độ cao nhảy
        rb.MovePosition(basePosition + Vector2.up * currentJumpOffset);

        // 4. Animation di chuyển & lật mặt
        animator.SetBool("isMoving", moveInput.sqrMagnitude > 0.01f);

        if (moveInput.x > 0.01f) sr.flipX = false;
        else if (moveInput.x < -0.01f) sr.flipX = true;
    }
}