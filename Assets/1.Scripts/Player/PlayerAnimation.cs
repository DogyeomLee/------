using UnityEngine;



public class PlayerAnimation : MonoBehaviour
{
    PlayerMovement playerMovement;
    Animator animator;

    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
         MoveAnimation();
    }
    private void MoveAnimation()
    {
        animator.SetBool("IsJump", playerMovement.IsJump);

        float targetSpeed = 0f;

        switch (playerMovement.CurrentState)
        {
            case PlayerState.Idle:
                targetSpeed = 0f;
                break;
            case PlayerState.Walk:
                targetSpeed = 0.5f;
                break;
            case PlayerState.Run:
                targetSpeed = 1f;
                break;
        }

        animator.SetFloat("Speed", targetSpeed, 0.1f, Time.deltaTime);
    }
}
