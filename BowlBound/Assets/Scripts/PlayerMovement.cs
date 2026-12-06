
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float crawlSpeed = 2.5f;

    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float doubleJumpForce = 12f;
    [SerializeField] private int maxJumps = 2;

    [Header("Crawl Settings")]
    [SerializeField] private float crawlHeight = 0.5f;
    [SerializeField] private float crawlVisualHeight = 0.6f;

    private Rigidbody2D rb;
    private BoxCollider2D playerCollider;
    private AbilitySacrificeManager abilityManager;

    private float moveInput;
    private int jumpsRemaining;
    private bool isCrawling;
    private bool doubleJumpPrimed;

    private Vector2 standingSize;
    private Vector2 standingOffset;
    private Vector3 standingScale;

    public int FacingDirection { get; private set; } = 1;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<BoxCollider2D>();
        abilityManager = GetComponent<AbilitySacrificeManager>();

        standingSize = playerCollider.size;
        standingOffset = playerCollider.offset;
        standingScale = transform.localScale;

        jumpsRemaining = GetAllowedJumpCount();
    }

    private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                moveInput = 0f;
                return;
            }

            HandleMovementInput();
            HandleJumpInput();
            HandleCrawlInput();
        }

    private void FixedUpdate()
    {
        float currentSpeed = isCrawling ? crawlSpeed : moveSpeed;

        rb.linearVelocity = new Vector2(
            moveInput * currentSpeed,
            rb.linearVelocity.y
        );
    }

    private bool CanUse(PlayerAbility ability)
    {
        return abilityManager == null ||
               abilityManager.CanUse(ability);
    }

    private int GetAllowedJumpCount()
    {
        bool canJump = CanUse(PlayerAbility.Jump);
        bool canDoubleJump = CanUse(PlayerAbility.DoubleJump);

        if (canJump && canDoubleJump)
            return maxJumps;

        if (canJump || canDoubleJump)
            return 1;

        return 0;
    }

    private void HandleMovementInput()
    {
        moveInput = 0f;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
        {
            if (CanUse(PlayerAbility.MoveLeft))
                moveInput = -1f;
        }

        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
        {
            if (CanUse(PlayerAbility.MoveRight))
                moveInput = 1f;
        }

        if (moveInput != 0)
            FacingDirection = moveInput > 0 ? 1 : -1;
    }

    private void HandleJumpInput()
    {
        if (Keyboard.current == null)
            return;

        if (!Keyboard.current.spaceKey.wasPressedThisFrame)
            return;

        if (isCrawling)
            return;

        bool canJump = CanUse(PlayerAbility.Jump);
        bool canDoubleJump = CanUse(PlayerAbility.DoubleJump);

        // Jump dan Double Jump aktif
        if (canJump && canDoubleJump)
        {
            if (jumpsRemaining <= 0)
                return;

            if (jumpsRemaining == maxJumps)
                PerformJump(jumpForce);
            else
                PerformJump(doubleJumpForce);

            jumpsRemaining--;
            return;
        }

        // Hanya Jump aktif
        if (canJump)
        {
            if (jumpsRemaining <= 0)
                return;

            PerformJump(jumpForce);
            jumpsRemaining--;
            return;
        }

        // Jump dikorbankan, Double Jump masih aktif
        if (!canJump && canDoubleJump)
        {
            if (!doubleJumpPrimed)
            {
                doubleJumpPrimed = true;
                Debug.Log("Double Jump prepared. Press Space again!");
                return;
            }

            PerformJump(doubleJumpForce);
            doubleJumpPrimed = false;
            jumpsRemaining = 0;
            return;
        }

        // Kedua ability dikorbankan
        jumpsRemaining = 0;
    }

    private void PerformJump(float force)
    {
        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            force
        );
    }

    private void HandleCrawlInput()
    {
        if (!CanUse(PlayerAbility.Crawl))
        {
            if (isCrawling)
                SetCrawling(false);

            return;
        }

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.sKey.wasPressedThisFrame)
            SetCrawling(!isCrawling);
    }

    private void SetCrawling(bool crawling)
    {
        isCrawling = crawling;

        if (isCrawling)
        {
            playerCollider.size = new Vector2(
                standingSize.x,
                crawlHeight
            );

            playerCollider.offset = new Vector2(
                standingOffset.x,
                standingOffset.y -
                (standingSize.y - crawlHeight) / 2f
            );

            transform.localScale = new Vector3(
                standingScale.x,
                standingScale.y * crawlVisualHeight,
                standingScale.z
            );
        }
        else
        {
            playerCollider.size = standingSize;
            playerCollider.offset = standingOffset;
            transform.localScale = standingScale;
        }
    }

    public void RefreshAbilityState(bool refillJumps = false)
    {
        if (!CanUse(PlayerAbility.Crawl) && isCrawling)
            SetCrawling(false);

        doubleJumpPrimed = false;

        int allowedJumps = GetAllowedJumpCount();

        if (refillJumps)
            jumpsRemaining = allowedJumps;
        else
            jumpsRemaining = Mathf.Min(
                jumpsRemaining,
                allowedJumps
            );
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpsRemaining = GetAllowedJumpCount();
            doubleJumpPrimed = false;
        }
    }
}
