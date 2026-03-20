using UnityEngine;

public class PlayerSoundManager : MonoBehaviour
{
    PlayerMovement playerMovement;
    AudioSource audioSource;

    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        MoveSound();
    }

    private void MoveSound()
    {
        switch (playerMovement.CurrentState)
        {
            case PlayerState.Idle:
                audioSource.volume = 0;
                break;
            case PlayerState.Walk:
                audioSource.volume = 1;
                audioSource.pitch = 2;
                break;
            case PlayerState.Run:
                audioSource.volume = 1;
                audioSource.pitch = 3;
                break;
        }
    }
}
