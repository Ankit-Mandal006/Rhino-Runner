using UnityEngine;

/// <summary>
/// Controls the Rhino player. Handles 3-lane switching (A/D, Arrows, or Screen Taps),
/// jumping (Space/W/Up/Swipe/Top Tap), and drives the animator state.
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Lane Settings")]
    public float[] lanePositions = { -3f, 0f, 3f };
    public float laneChangeSpeed = 14f;
    private int currentLane = 1; // Start in center lane

    [Header("Jump Settings")]
    public float jumpForce = 11f;
    public float gravity = -30f;
    private float verticalVelocity = 0f;
    private bool isJumping = false;
    private float groundY = 0f;

    [Header("Game Juice")]
    public GameObject jumpDustPrefab;
    public GameObject runningDustPrefab;
    public float runningDustInterval = 0.2f;
    private float lastDustTime = 0f;

    [Header("References")]
    private Animator animator;

    private bool inputEnabled = true; // Default to true so controls work immediately

    private Vector2 touchStartPos;

    private void Start()
    {
        animator = GetComponentInChildren<Animator>();

        // Place at center lane
        Vector3 pos = transform.position;
        pos.x = lanePositions[1];
        pos.y = groundY;
        transform.position = pos;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStateChanged += OnGameStateChanged;
            inputEnabled = (GameManager.Instance.CurrentState == GameManager.GameState.Playing);
        }
        else
        {
            inputEnabled = true;
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnGameStateChanged -= OnGameStateChanged;
    }

    private void OnGameStateChanged(GameManager.GameState state)
    {
        switch (state)
        {
            case GameManager.GameState.MainMenu:
                inputEnabled = false;
                if (animator != null) animator.SetFloat("Speed", 0f);
                break;

            case GameManager.GameState.Playing:
                inputEnabled = true;
                break;

            case GameManager.GameState.GameOver:
                inputEnabled = false;
                if (animator != null) animator.SetFloat("Speed", 0f);
                break;
        }
    }

    private void Update()
    {
        if (!inputEnabled) return;

        HandleInput();
        HandleMovement();

        // Update Animator Speed based on GameManager speed
        if (animator != null && GameManager.Instance != null)
        {
            float animSpeed = Mathf.Clamp01(GameManager.Instance.gameSpeed / 12f);
            animator.SetFloat("Speed", animSpeed);
        }
    }

    private void HandleInput()
    {
        bool moveLeft = Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow);
        bool moveRight = Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow);
        bool doJump = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);

        // Swipe / Touch Controls
        if (Input.GetMouseButtonDown(0))
        {
            touchStartPos = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(0))
        {
            Vector2 touchEndPos = Input.mousePosition;
            Vector2 delta = touchEndPos - touchStartPos;

            // Swipe Threshold
            if (delta.magnitude > 40f)
            {
                // Horizontal Swipe
                if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
                {
                    if (delta.x > 0) moveRight = true;
                    else moveLeft = true;
                }
                // Vertical Swipe
                else
                {
                    if (delta.y > 0) doJump = true;
                }
            }
            // Tap fallback (jump if tapping top half, move if tapping sides)
            else
            {
                float screenWidth = Screen.width;
                float screenHeight = Screen.height;

                if (touchStartPos.y > screenHeight * 0.7f) doJump = true;
                else if (touchStartPos.x < screenWidth * 0.35f) moveLeft = true;
                else if (touchStartPos.x > screenWidth * 0.65f) moveRight = true;
            }
        }

        // Execute Lane Change
        if (moveLeft && currentLane > 0)
        {
            currentLane--;
        }
        else if (moveRight && currentLane < lanePositions.Length - 1)
        {
            currentLane++;
        }

        // Execute Jump
        if (doJump && !isJumping)
        {
            isJumping = true;
            verticalVelocity = jumpForce;

            // Play Jump SFX
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayJump();

            // Spawn jump dust particle (Resized to 0.005x)
            if (jumpDustPrefab != null)
            {
                GameObject dust = Instantiate(jumpDustPrefab, transform.position, Quaternion.identity);
                Destroy(dust, 3f);
            }
        }
    }

    private void HandleMovement()
    {
        Vector3 pos = transform.position;

        // Smooth horizontal lane switching
        float targetX = lanePositions[currentLane];
        pos.x = Mathf.Lerp(pos.x, targetX, laneChangeSpeed * Time.deltaTime);

        // Vertical jump physics
        if (isJumping)
        {
            verticalVelocity += gravity * Time.deltaTime;
            pos.y += verticalVelocity * Time.deltaTime;

            if (pos.y <= groundY)
            {
                pos.y = groundY;
                isJumping = false;
                verticalVelocity = 0f;
            }
        }
        else
        {
            // Spawn running dust periodically when on the ground
            if (Time.time - lastDustTime > runningDustInterval && runningDustPrefab != null && GameManager.Instance != null && GameManager.Instance.CurrentState == GameManager.GameState.Playing)
            {
                lastDustTime = Time.time;
                GameObject dust = Instantiate(runningDustPrefab, transform.position, Quaternion.identity);
                Destroy(dust, 1.5f);
            }
        }

        transform.position = pos;
    }

    public void TriggerDeath()
    {
        if (animator != null)
        {
            animator.SetFloat("Speed", 0f);
            animator.SetTrigger("Die");
        }
    }

    public void SetInputEnabled(bool enabled)
    {
        inputEnabled = enabled;
    }

    public int GetCurrentLane() => currentLane;
    public bool IsJumping() => isJumping;
}
