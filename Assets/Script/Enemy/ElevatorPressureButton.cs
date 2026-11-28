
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

    private BoxCollider2D triggerZone;
    private bool isPressed = false;

    private void Awake()
    {
        triggerZone = GetComponent<BoxCollider2D>();
        triggerZone.isTrigger = true;

        if (buttonAnimator == null)
            buttonAnimator = GetComponent<Animator>();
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

        Debug.Log("BUTTON: Da nhan nut!");

        // Doi mot luc roi moi chay thang may
        StartCoroutine(StartElevatorAfterDelay());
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
