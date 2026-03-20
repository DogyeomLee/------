using System;
using UnityEngine;
using UnityEngine.InputSystem;

public enum PlayerState
{
    Idle,
    Walk,
    Run
}

public class PlayerMovement : MonoBehaviour
{
    [Header("플레이어 설정")]
    public float moveSpeed = 5f;
    public float walkSpeed = 5;
    public float runSpeed = 8f;
    public float jumpPower = 2f;

    private Rigidbody rb;
    private Vector2 inputDirection; 

    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction runAction;

    [SerializeField]
    private PlayerState state;
    private bool isJump;
    public bool IsJump => isJump;
    private int jumpCount = 0;    
    public int maxJumpCount = 2;
    public PlayerState CurrentState => state;

    public PlayerCondition playerCondition;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerInput = GetComponent<PlayerInput>();
        playerCondition = GetComponent<PlayerCondition>();
        state = PlayerState.Idle;

        moveAction = playerInput.actions["Move"];
        jumpAction = playerInput.actions["Jump"];
        runAction = playerInput.actions["Sprint"];
    }

    void Update()
    {
        inputDirection = moveAction.ReadValue<Vector2>();
        
        UpdateState();

        if(jumpAction.WasPerformedThisFrame())
        {
            if(jumpCount < maxJumpCount && playerCondition.HasStamina)
            {
                jump();
            }
        }
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        if(inputDirection == Vector2.zero)
        {
            return;
        }

        if(CurrentState == PlayerState.Run)
        {
            moveSpeed = runSpeed;
        }
        else
        {
            moveSpeed = walkSpeed;
        }

        Vector3 moveDirection = new Vector3(inputDirection.x, 0, inputDirection.y).normalized;

        rb.MovePosition(rb.position + moveDirection * moveSpeed * Time.fixedDeltaTime);


        if (moveDirection != Vector3.zero)
        {
            rb.rotation = Quaternion.LookRotation(moveDirection);
        }
    }
    private void jump()
    {
        rb.AddForce(Vector3.up * jumpPower, ForceMode.Impulse);
        playerCondition.UseStamina(10);
        
        jumpCount ++;
        isJump = true;
    }

    private void UpdateState()
    {
        if (inputDirection == Vector2.zero)
        {
            state = PlayerState.Idle;
            playerCondition.Rest(5f * Time.deltaTime);
        }
        else
        {
            if(runAction.IsPressed() && playerCondition.HasStamina)
            {
                state = PlayerState.Run;
                playerCondition.UseStamina(15f * Time.deltaTime);
            }
            else
            {
                state = PlayerState.Walk;
                playerCondition.Rest(1f * Time.deltaTime);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isJump = false;
            jumpCount = 0;
        }
    }
}
