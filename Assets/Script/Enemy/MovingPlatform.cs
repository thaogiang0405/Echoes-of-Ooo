using UnityEngine;

[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    private Rigidbody2D rb;
    private Vector2 startPosition;
    private Vector2 endPosition;
    private Vector2 target;

    public Vector2 Velocity { get; private set; }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (pointA == null || pointB == null)
        {
            enabled = false;
            return;
        }

        startPosition = rb.position;

        // Chi di chuyen ngang, giu nguyen do cao
        endPosition = new Vector2(
            startPosition.x + pointB.position.x
            - pointA.position.x,
            startPosition.y
        );

        target = endPosition;
    }

    void FixedUpdate()
    {
        Vector2 nextPosition = Vector2.MoveTowards(
            rb.position,
            target,
            speed * Time.fixedDeltaTime
        );

        Velocity = (nextPosition - rb.position)
            / Time.fixedDeltaTime;

        rb.MovePosition(nextPosition);

        // Doi huong khi den dich
        if (nextPosition == target)
        {
            target = target == endPosition
                ? startPosition
                : endPosition;
        }
    }

    void OnDisable()
    {
        Velocity = Vector2.zero;
    }
}