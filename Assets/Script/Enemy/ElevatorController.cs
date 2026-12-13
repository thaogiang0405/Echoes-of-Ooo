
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

    [Header("Safety")]
    [SerializeField] private BoxCollider2D safetySensor;

    private Rigidbody2D rb;
    private Vector2 targetPosition;

    private bool moving = false;
    private bool goingDown = true;
    private bool activated = false;
    private bool blockedByPlayer = false;

    private float waitTimer;
    private float fixedX;

    public bool IsMoving => moving && !blockedByPlayer;
    public bool IsActivated => activated;
    public bool IsGoingDown => goingDown;
    public bool IsBlocked => blockedByPlayer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        if (safetySensor == null)
        {
            Transform sensor = transform.Find("SafetySensor");

            if (sensor != null)
                safetySensor = sensor.GetComponent<BoxCollider2D>();
        }

        if (safetySensor != null)
            safetySensor.isTrigger = true;
        else
            Debug.LogWarning("ELEVATOR: Chua gan SafetySensor!", this);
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
        if (!activated)
            return;

        if (!moving)
        {
            waitTimer -= Time.fixedDeltaTime;

            if (waitTimer <= 0f)
                ActivateElevator();

            return;
        }

        // Tinh vi tri di chuyen tiep theo
        Vector2 nextPosition = Vector2.MoveTowards(
            rb.position,
            new Vector2(fixedX, targetPosition.y),
            Mathf.Max(0f, moveSpeed) *
            Time.fixedDeltaTime
        );

        // Kiem tra Player khi thang di xuong
        float downwardStep = Mathf.Max(
            0f, rb.position.y - nextPosition.y
        );

        if (downwardStep > 0f &&
            HasPlayerBelow(downwardStep))
        {
            if (!blockedByPlayer)
            {
                blockedByPlayer = true;

                Debug.Log(
                    "ELEVATOR: Co Player ben duoi, tam dung!"
                );
            }

            return;
        }

        // Player da roi khoi vung nguy hiem
        if (blockedByPlayer)
        {
            blockedByPlayer = false;

            Debug.Log(
                "ELEVATOR: An toan, tiep tuc di chuyen!"
            );
        }

        rb.MovePosition(nextPosition);

        if (Mathf.Abs(
            nextPosition.y - targetPosition.y
        ) <= 0.001f)
        {
            moving = false;
            blockedByPlayer = false;

            Debug.Log(
                goingDown
                ? "ELEVATOR: Da den tang duoi!"
                : "ELEVATOR: Da den tang tren!"
            );

            goingDown = !goingDown;

            waitTimer = Mathf.Max(0f, waitTime);
        }
    }

    // KIEM TRA PLAYER BEN DUOI
    private bool HasPlayerBelow(float downwardStep)
    {
        if (safetySensor == null ||
            !safetySensor.isActiveAndEnabled)
            return false;

        Bounds bounds = safetySensor.bounds;

        Vector2 center = bounds.center;
        Vector2 size = bounds.size;

        // Mo rong vung kiem tra theo buoc di xuong
        center.y -= downwardStep * 0.5f;
        size.y += downwardStep;

        Collider2D[] hits = Physics2D.OverlapBoxAll(
            center,
            size,
            0f
        );

        foreach (Collider2D hit in hits)
        {
            if (hit == null || hit.isTrigger)
                continue;

            Transform current = hit.transform;

            while (current != null)
            {
                if (current.CompareTag("Player"))
                    return true;

                current = current.parent;
            }
        }

        return false;
    }

    // GOI TU CONG TAC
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

        ActivateElevator();
    }

    // BAT DAU MOT LUOT DI CHUYEN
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

        blockedByPlayer = false;
        moving = true;

        Debug.Log(
            goingDown
            ? "ELEVATOR: Dang di xuong..."
            : "ELEVATOR: Dang di len..."
        );
    }
}
