using UnityEngine;
using UnityEngine.InputSystem;
using System.Threading.Tasks;
using UnityEngine.SceneManagement;

public class PlayerControler : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed;
    public float acceleration;
    public float deceleration;
    public int facingDirection = 0; // 1 for right, -1 for left
    private float moveInput;
    
    public Animator animator;

    [Header("Jumping")]
    public float jumpForce;
    public float walljumpSpeed;
    private bool doubleJumpAvailable;
    private bool isGravitySwitchAvailable = true;
    public float gravityCooldown = 1f;
    public bool isUpsideDown = false;

    [Header("Dashing")]
    public float dashSpeed = 30f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 1f;
    private bool isDashing;
    private float lastDashTime;

    [Header("Shrinking")]
    public bool isShrinked = false;
    public float shrinkRayLength = 0.5f;
    public float shrinkRayOffset = 0.5f;

    [Header("Collision Checks")]
    public float groundRayLength;
    public float groundRayOffset;
    public float wallRayLength;
    public float wallRayOffset;
    public LayerMask whatIsPlatform;
    public bool isGrounded;
    public bool isTouchingWall;
    public Collider2D playerCollider;
    public bool canRightWallJump;
    public bool canLeftWallJump;
    public bool ignoreHorizontalInput;

    [Header("Abilities")]
    public bool canDoubleJump { get; private set; }
    public bool canDash { get; private set; }
    public bool canGravityFlip { get; private set; }
    public bool canShrink { get; private set; }
    public bool canWallJump { get; private set; }

    [Header("Interaction")]
    public LayerMask interactionLayer;
    private GameObject currentInteractable;
    public GameObject elevator;

    // Component References
    private Rigidbody2D rb;
    private InputSystem_Actions inputActions;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        inputActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        inputActions.Robot.Enable();
        
        // Handle movement input
        inputActions.Robot.Left.performed += ctx => moveInput = -1f;
        inputActions.Robot.Right.performed += ctx => moveInput = 1f;
        inputActions.Robot.Left.canceled += ctx => { if (moveInput < 0f) moveInput = 0f; };
        inputActions.Robot.Right.canceled += ctx => { if (moveInput > 0f) moveInput = 0f; };

        // Jumping
        inputActions.Robot.Jump.performed += ctx => Jump();

        // Dashing
        inputActions.Robot.Dash.performed += ctx => Dash();

        //Gravity flip
        inputActions.Robot.Gravity.performed += ctx => GravityFlip();

        // Shrink
        inputActions.Robot.Shrink.performed += ctx => ToggleShrink();

        // Interact
        inputActions.Robot.Interact.performed += ctx => Interact();
    }

    private void OnDisable()
    {
        inputActions.Robot.Disable();

        // It's good practice to unsubscribe from events, although with lambda expressions it can be tricky.
        // For this to work correctly, the lambdas should be converted to methods.
        // However, for now, just disabling the action map is the most critical part.
    }

    void FixedUpdate()
    {   
        if (isDashing)
        {
            return; // Don't apply regular movement while dashing
        }

        if (rb.velocity.x > 0.1f)
        {
            facingDirection = 1;
        }
        else if (rb.velocity.x < -0.1f)
        {
            facingDirection = -1;
        }
        else
        {
            facingDirection = 0;
        }
        if(ignoreHorizontalInput)
        {
            moveInput = 0f;
            ignoreHorizontalInput = false;
        }
        // Apply movement with acceleration and deceleration
        float targetSpeed = moveInput * moveSpeed;
        float speedDif = targetSpeed - rb.velocity.x;
        float accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? acceleration : deceleration;
        float movement = Mathf.Pow(Mathf.Abs(speedDif) * accelRate, 0.9f) * Mathf.Sign(speedDif);
        
        rb.AddForce(movement * Vector2.right);
        
        CheckSurroundings();

        animator.SetInteger("direction", facingDirection);

    }

    private void Interact()
    {
        if (currentInteractable != null)
        {
            elevatorScript es = elevator.GetComponent<elevatorScript>();
            switch (currentInteractable.tag)
            {
                case "green box":
                    Debug.Log("Interacting with green box.");
                    elevator.GetComponent<elevatorScript>().Activate();
                    break;
                case "red box":
                    RedBoxInteraction();
                    Debug.Log("Interacting with red box.");
                    elevator.GetComponent<elevatorScript>().Activate();
                    break;
                case "elevator":
                    Debug.Log("Interacting with elevator.");
                    elevator.GetComponent<elevatorScript>().Travel();
                    break;
            }
        }
    }

    private void RedBoxInteraction()
    {
        gameManager.Instance.RemoveAbility();
        Debug.Log("Red box interaction completed ");
    }

    private void ToggleShrink()
    {
        if (canShrink)
        {
            if(isShrinked)
            {
                // Revert to original size
                if(ThereIsSpaceAbove() && !isTouchingWall)
                {
                    if(isUpsideDown)
                    {
                        transform.localScale = new Vector3(1.5f, -1.5f, 1f);
                        isShrinked = false;
                    }
                    else
                    {
                        transform.localScale = new Vector3(1.5f, 1.5f, 1f);
                        isShrinked = false;
                    }
                }
            }
            else
            {
                if (isUpsideDown)
                {
                    // Shrink to half size
                    transform.localScale = new Vector3(0.5f, -0.5f, 1f);
                    isShrinked = true;
                }
                else
                {
                    // Shrink to half size
                    transform.localScale = new Vector3(0.5f, 0.5f, 1f);
                    isShrinked = true;
                }
            }
        }
    }

    private bool ThereIsSpaceAbove()
    {
        Vector3 rayOrigin = transform.position + new Vector3(0, shrinkRayOffset, 0);
        RaycastHit2D hit = Physics2D.Raycast(rayOrigin, Vector2.up, shrinkRayLength, whatIsPlatform);
        Debug.DrawRay(rayOrigin, Vector2.up * shrinkRayLength, Color.blue);

        return hit.collider == null;
    }

    private void Dash()
    {
        if (Time.time >= lastDashTime + dashCooldown && canDash)
        {
            isDashing = true;
            lastDashTime = Time.time;
            float dashDirection = (facingDirection != 0) ? facingDirection : 1;
            rb.velocity = new Vector2(dashDirection * dashSpeed, 0);
            rb.gravityScale = 0; // Temporarily disable gravity
            Invoke(nameof(StopDashing), dashDuration);
        }
    }

    private void StopDashing()
    {
        isDashing = false;
        rb.gravityScale = isUpsideDown ? -1 : 1; // Restore gravity based on orientation
    }

    private void GravityFlip()
    {
        if (canGravityFlip && isGravitySwitchAvailable)
        {
            // Physics2D.gravity = -Physics2D.gravity;
            Vector3 currentScale = transform.localScale;
            currentScale.y *= -1;
            transform.localScale = currentScale;
            isUpsideDown = !isUpsideDown;
            rb.gravityScale = isUpsideDown ? -2 : 2;
            isGravitySwitchAvailable = false;
            gravityCooldownTimer();
        }
    }

    private async void gravityCooldownTimer()
    {
        await System.Threading.Tasks.Task.Delay((int)(gravityCooldown * 1000));
        isGravitySwitchAvailable = true;
    }

    private void Jump()
    {
        animator.SetTrigger("jump");
        if (isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            doubleJumpAvailable = true;
            if(isUpsideDown)
                {
                    rb.velocity = new Vector2(rb.velocity.x, -rb.velocity.y);
                }
        }
        else if (canDoubleJump && doubleJumpAvailable)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            doubleJumpAvailable = false;
            if(isUpsideDown)
                {
                    rb.velocity = new Vector2(rb.velocity.x, -rb.velocity.y);
                }
        }
        else if (canWallJump && isTouchingWall)
        {
            if(canRightWallJump)
            {
                rb.velocity = new Vector2(-walljumpSpeed, jumpForce);
                ignoreHorizontalInput = true;
            }
            else if (canLeftWallJump)
            {
                rb.velocity = new Vector2(walljumpSpeed, jumpForce);
                ignoreHorizontalInput = true;
            }
            if(isUpsideDown)
            {
                rb.velocity = new Vector2(rb.velocity.x, -rb.velocity.y);
            }
        }
    }

    void CheckSurroundings()
    {
        // Ground check
        Vector3 groundRayOrigin = transform.position + new Vector3(0, groundRayOffset, 0);
        RaycastHit2D groundHit = Physics2D.Raycast(groundRayOrigin, Vector2.down, groundRayLength, whatIsPlatform);
        Debug.DrawRay(groundRayOrigin, Vector2.down * groundRayLength, Color.green);

        if (groundHit.collider != null)
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }

        // Wall check
        Vector3 wallRayRightOrigin = transform.position + new Vector3(wallRayOffset, 0, 0);
        RaycastHit2D rightWallHit = Physics2D.Raycast(wallRayRightOrigin, Vector2.right, wallRayLength, whatIsPlatform);
        Debug.DrawRay(wallRayRightOrigin, Vector2.right * wallRayLength, Color.red);

        if (rightWallHit.collider != null)
        {
            canRightWallJump = true;
        }
        else
        {
            canRightWallJump = false;
        }

        Vector3 wallRayLeftOrigin = transform.position - new Vector3(wallRayOffset, 0, 0);
        RaycastHit2D leftWallHit = Physics2D.Raycast(wallRayLeftOrigin, Vector2.left, wallRayLength, whatIsPlatform);
        Debug.DrawRay(wallRayLeftOrigin, Vector2.left * wallRayLength, Color.red);

        if (leftWallHit.collider != null)
        {
            canLeftWallJump = true;
        }
        else
        {
            canLeftWallJump = false;
        }
        
        isTouchingWall = (rightWallHit.collider != null) || (leftWallHit.collider != null);
    }

    public void SetAbilities(bool doubleJump, bool dash, bool gravityFlip, bool shrink, bool wallJump)
    {
        canDoubleJump = doubleJump;
        canDash = dash;
        canGravityFlip = gravityFlip;
        canShrink = shrink;
        canWallJump = wallJump;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Collided with: " + collision.gameObject.name);
        if (collision.gameObject.layer == LayerMask.NameToLayer("interactionLayer"))
        {
            currentInteractable = collision.gameObject;
            Debug.Log("Entered interactable zone: " + collision.gameObject.name);
        }
        if (collision.gameObject.layer == LayerMask.NameToLayer("deathzone"))
        {
            Debug.Log("Player entered deathzone, reloading scene.");
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject == currentInteractable)
        {
            currentInteractable = null;
            Debug.Log("Exited interactable zone: " + collision.gameObject.name);
        }
    }
}
