
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class ElevatorPressureButton : MonoBehaviour
{
    [Header("Elevator")]
    [SerializeField] private ElevatorController elevator;

    [Header("Animation")]
    [SerializeField] private Animator buttonAnimator;

    [Header("Detection")]
    [SerializeField] private float minFallSpeed = 0.1f;
    [SerializeField] private float topTolerance = 0.15f;

    [Header("Delay")]
    [SerializeField] private float elevatorDelay = 1f;

    [Header("Audio")]
    [SerializeField] private AudioSource switchSound;

    [SerializeField, Range(0f, 1f)]
    private float switchVolume = 0.6f;

    private BoxCollider2D triggerZone;
    private bool isPressed = false;

    private void Awake()
    {
        triggerZone = GetComponent<BoxCollider2D>();
        triggerZone.isTrigger = true;

        if (buttonAnimator == null)
            buttonAnimator = GetComponent<Animator>();

        // Tu dong tim Audio Source
        if (switchSound == null)
            switchSound = GetComponentInChildren<AudioSource>();

        // Cau hinh am thanh
        if (switchSound != null)
        {
            switchSound.playOnAwake = false;
            switchSound.loop = false;
            switchSound.spatialBlend = 0f;
            switchSound.volume = 1f;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryPress(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryPress(other);
    }

    private void TryPress(Collider2D other)
    {
        if (isPressed)
            return;

        Rigidbody2D playerRb = other.attachedRigidbody;

        if (playerRb == null)
            return;

        if (!playerRb.CompareTag("Player"))
            return;

        if (playerRb.linearVelocity.y >= -minFallSpeed)
            return;

        float playerFeet = other.bounds.min.y;
        float buttonTop = triggerZone.bounds.max.y;

        if (playerFeet < buttonTop - topTolerance)
            return;

        Press();
    }

    private void Press()
    {
        if (elevator == null)
        {
            Debug.LogWarning(
                "BUTTON: Chua gan ElevatorController!",
                this
            );
            return;
        }

        isPressed = true;

        // Animation nut lun xuong ngay lap tuc
        if (buttonAnimator != null)
            buttonAnimator.SetTrigger("Press");

        // Phat am thanh cong tac
        PlaySwitchSound();

        Debug.Log("BUTTON: Da nhan nut!");

        // Doi mot luc roi moi chay thang may
        StartCoroutine(StartElevatorAfterDelay());
    }

    private void PlaySwitchSound()
    {
        if (switchSound == null || switchSound.clip == null)
            return;

        switchSound.PlayOneShot(
            switchSound.clip,
            switchVolume
        );

        Debug.Log("BUTTON: Da phat am thanh!");
    }

    private IEnumerator StartElevatorAfterDelay()
    {
        Debug.Log("ELEVATOR: Dang cho...");

        yield return new WaitForSeconds(
            Mathf.Max(0f, elevatorDelay)
        );

        if (elevator != null)
        {
            elevator.ActivateElevator();

            Debug.Log("ELEVATOR: Bat dau di chuyen!");
        }
    }
}
