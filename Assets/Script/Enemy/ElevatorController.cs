
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ElevatorController : MonoBehaviour
{
    [Header("Positions")]
    [SerializeField] private Transform topPoint;
    [SerializeField] private Transform bottomPoint;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float waitTime = 2f;

    [Header("Settings")]
    [SerializeField] private bool autoMove = false;

    private Rigidbody2D rb;
    private Vector2 targetPosition;

    private bool moving = false;
    private bool goingDown = true;
    private bool activated = false;

    private float waitTimer;
    private float fixedX;

    public bool IsMoving => moving;
    public bool IsActivated => activated;
    public bool IsGoingDown => goingDown;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
    }

    private void Start()
    {
        if (topPoint == null || bottomPoint == null)
        {
            Debug.LogError(
                "ELEVATOR: Chua gan TopPoint hoac BottomPoint!",
                this
            );

            enabled = false;
            return;
        }

        // Giu nguyen vi tri Platform trong Scene
        fixedX = rb.position.x;

        targetPosition = new Vector2(
            fixedX,
            bottomPoint.position.y
        );

        moving = false;
        goingDown = true;
        activated = autoMove;

        waitTimer = Mathf.Max(0f, waitTime);

        Debug.Log(
            activated
            ? "ELEVATOR: Che do tu dong!"
            : "ELEVATOR: Dang dung yen, cho kich hoat!"
        );
    }

    private void FixedUpdate()
    {
        // Chua nhan cong tac thi dung yen
        if (!activated)
            return;

        // Khi dang dung o mot tang
        if (!moving)
        {
            waitTimer -= Time.fixedDeltaTime;

            if (waitTimer <= 0f)
                ActivateElevator();

            return;
        }

        // Chi di chuyen theo truc Y
        Vector2 nextPosition = Vector2.MoveTowards(
            rb.position,
            new Vector2(fixedX, targetPosition.y),
            Mathf.Max(0f, moveSpeed) *
            Time.fixedDeltaTime
        );

        rb.MovePosition(nextPosition);

        // Kiem tra da den tang chua
        if (Mathf.Abs(
            nextPosition.y - targetPosition.y
        ) <= 0.001f)
        {
            moving = false;

            Debug.Log(
                goingDown
                ? "ELEVATOR: Da den tang duoi!"
                : "ELEVATOR: Da den tang tren!"
            );

            // Dao chieu cho chuyen tiep theo
            goingDown = !goingDown;

            // Dung lai tai tang
            waitTimer = Mathf.Max(0f, waitTime);
        }
    }

    // Goi tu cong tac de khoi dong he thong
    public void StartElevatorSystem()
    {
        if (activated || !isActiveAndEnabled)
            return;

        if (topPoint == null || bottomPoint == null)
            return;

        activated = true;
        goingDown = true;
        waitTimer = 0f;

        Debug.Log(
            "ELEVATOR: Da kich hoat, bat dau che do len xuong!"
        );

        // Lan dau tien cho thang di xuong ngay
        ActivateElevator();
    }

    // Bat dau mot luot di chuyen
    public void ActivateElevator()
    {
        if (moving || !isActiveAndEnabled)
            return;

        if (topPoint == null || bottomPoint == null)
            return;

        if (moveSpeed <= 0f)
        {
            Debug.LogWarning(
                "ELEVATOR: Move Speed phai lon hon 0!",
                this
            );
            return;
        }

        activated = true;

        float destinationY = goingDown
            ? bottomPoint.position.y
            : topPoint.position.y;

        targetPosition = new Vector2(
            fixedX,
            destinationY
        );

        moving = true;

        Debug.Log(
            goingDown
            ? "ELEVATOR: Dang di xuong..."
            : "ELEVATOR: Dang di len..."
        );
    }
}
