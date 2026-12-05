using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class QueenMagicProjectile : MonoBehaviour
{
    [SerializeField, Min(0f)] private float speed = 6f;
    [SerializeField, Min(0.1f)] private float lifetime = 2f;

    private void Start()
    {
        GetComponent<Rigidbody2D>().linearVelocity =
            (Vector2)transform.right * speed;

        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            Destroy(gameObject);
    }
}
