using System.Collections;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    public bool isFrozen = false;
    public float originalMoveSpeed;
    public float originalJumpSpeed;
    public float moveSpeed;
    public float jumpSpeed;
    public float currentXVelocity;
    public float currentYVelocity;

    public PlayerCloning ClonePlayer;


    public GameObject RightFace;
    public GameObject LeftFace;

    public Transform groundCheck;
    public float groundCheckRadius = 0.08f;
    public bool isGrounded;
    public LayerMask groundLayer;
    public LayerMask wallLayer;

    private Rigidbody2D rb;

    public WaterScript water;
    public WaterTimerUI timerUI;

    public Transform RightWallCheck;
    public Transform LeftWallCheck;
    public float wallCheckRadius = 0.3f;
    private bool isTouchingRightWall;
    private bool isTouchingLeftWall;

    public bool facingLeft;


    private MovingPlatform currentPlatform;

    [SerializeField] private AudioSource JumpSound;

    public ShooterScript shoot;
    [SerializeField] private RotateGun rightGun;
    [SerializeField] private RotateGun leftGun;

    public PlayerManaging manager;

    private bool hasCollided = false;


    void Start()
    {
        Time.timeScale = 1f;
        moveSpeed = originalMoveSpeed;
        jumpSpeed = originalJumpSpeed;
        facingLeft = false;
        dead = false;
    }
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        RightFace.SetActive(true);
        LeftFace.SetActive(false);
    }


    void OnCollisionEnter2D(Collision2D other)
    {
        MovingPlatform platform = other.gameObject.GetComponent<MovingPlatform>();
        ButtonPlatform platform2 = other.gameObject.GetComponent<ButtonPlatform>();

        if (platform != null)
        {
            currentPlatform = platform;
            transform.SetParent(platform.transform);
        }

        if (this.hasCollided)
        {
            return;
        }
        this.hasCollided = true;
        ICollectibles collectible = other.gameObject.GetComponent<ICollectibles>();
        if (collectible != null)
        {
            collectible.CollectItem();
        }
    }

    void LateUpdate()
    {
        this.hasCollided = false;
    }

    void OnCollisionExit2D(Collision2D other)
    {
        if (currentPlatform != null && other.gameObject == currentPlatform.gameObject)
        {
            transform.SetParent(null);
            currentPlatform = null;
        }
    }

    void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
    }

    void CheckWall()
    {
        isTouchingRightWall = Physics2D.OverlapCircle(
            RightWallCheck.position,
            wallCheckRadius,
            wallLayer
        );
        isTouchingLeftWall = Physics2D.OverlapCircle(
            LeftWallCheck.position,
            wallCheckRadius,
            wallLayer
        );
    }

    public event Action OnQPressed;
    public event Action OnEPressed;

    private float jumpTimer;
    private float coyoteTimer;
    
    enum MovementStates
    {
        nothing,
        left,
        right,
        jump,
    }

    void Update()
    {

        if (isFrozen)
        {
            return;
        }

        CheckGround();
        CheckWall();

        currentXVelocity = rb.linearVelocity.x;
        currentYVelocity = rb.linearVelocity.y;

        MovementStates state = MovementStates.nothing;

        if (Keyboard.current == null){return;}
        if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
        {
            state = MovementStates.left;
        }
        if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
        {
            state = MovementStates.right;
        }
        if (Keyboard.current.upArrowKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame)
        {
            jumpTimer = 0.1f;
        }

        if (jumpTimer >= 0)
        {
            jumpTimer -= Time.deltaTime;
        }
        if (jumpTimer>0)
        {
            if ((coyoteTimer > 0 || isGrounded || isTouchingRightWall || isTouchingLeftWall) && state != MovementStates.jump)
            {
                state = MovementStates.jump;
                jumpTimer = 0f;
            }
            else if (water != null)
            {
                if (water.inWater)
                {
                    state = MovementStates.jump;
                    jumpTimer = 0f;
                }
            }
        }

        if (isGrounded)
        {
            coyoteTimer = 0.12f;
        }
        if (!isGrounded)
        {
            coyoteTimer -= Time.deltaTime;
        }

        switch (state)
        {
            case MovementStates.nothing:
                break;
            case MovementStates.left:
                transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);
                facingLeft = true;
                break;
            case MovementStates.right:
                transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
                facingLeft = false;
                break;
            case MovementStates.jump:   
                rb.linearVelocity = new Vector2 (
                    currentXVelocity,
                    jumpSpeed);
                JumpSound.Play(); 
                break;
        }

        if (facingLeft)
        {
            LeftFace.SetActive(true);
            RightFace.SetActive(false);
        }
        else
        {
            LeftFace.SetActive(false);
            RightFace.SetActive(true);
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (facingLeft)
            {
                float angleInRadians = leftGun.currentZangle * Mathf.Deg2Rad;
                Vector2 direction = new Vector2 (-1 * Mathf.Cos(angleInRadians), -1 * Mathf.Sin(angleInRadians));
                shoot.Shoot(direction);
            }
            else
            {
                float angleInRadians = rightGun.currentZangle * Mathf.Deg2Rad;
                Vector2 direction = new Vector2 (Mathf.Cos(angleInRadians), Mathf.Sin(angleInRadians));
                shoot.Shoot(direction);
            }
        }
        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            ClonePlayer.ClonePlayer();
        }
        if (Keyboard.current.qKey.isPressed)
        {
            OnQPressed?.Invoke();
        }
        if (Keyboard.current.eKey.isPressed)
        {
            OnEPressed?.Invoke();
        }
        if (Keyboard.current.qKey.isPressed)
        {
            Application.Quit();
        }
    }
    public bool dead;
    public event Action OnPlayerDeath;
    public void KillPlayer()
    {
        if (!dead)
        {
            OnPlayerDeath?.Invoke();
            StartCoroutine("DespawnClone");
            dead = true;
        }
    }

    IEnumerator DespawnClone()
    {
        yield return new WaitForSecondsRealtime(3f);
        ClonePlayer.DespawnClone();
    }
}


