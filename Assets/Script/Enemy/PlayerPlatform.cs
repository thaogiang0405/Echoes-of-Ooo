
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlayerPlatform : MonoBehaviour
{
    public LayerMask platformLayer;

    private BoxCollider2D bodyCollider;
    private Rigidbody2D rb;

    void Awake()
    {
        bodyCollider = GetComponent<BoxCollider2D>();
        rb = GetComponent<Rigidbody2D>();
    }

    public float PlatformVelocityX
    {
        get
        {
            if (rb.linearVelocity.y > 0.1f)
                return 0f;

            Bounds bounds = bodyCollider.bounds;

            for (int i = -1; i <= 1; i++)
            {
                Vector2 origin = new Vector2(
                    bounds.center.x +
                    i * bounds.extents.x * 0.8f,
                    bounds.min.y + 0.05f
                );

                RaycastHit2D hit = Physics2D.Raycast(
                    origin,
                    Vector2.down,
                    0.15f,
                    platformLayer
                );

                if (hit.collider == null)
                    continue;

                MovingPlatform platform =
                    hit.collider.GetComponentInParent
                    <MovingPlatform>();

                if (platform != null)
                    return platform.Velocity.x;
            }

            return 0f;
        }
    }
}
