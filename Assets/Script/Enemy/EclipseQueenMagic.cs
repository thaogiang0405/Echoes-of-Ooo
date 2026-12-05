using UnityEngine;

public class EclipseQueenMagic : MonoBehaviour
{
    [SerializeField] private Transform castPoint;
    [SerializeField] private QueenMagicProjectile projectilePrefab;

    public void SpawnMagicProjectile()
    {
        if (castPoint == null || projectilePrefab == null)
        {
            Debug.LogWarning("Chưa gán Cast Point hoặc Projectile Prefab.", this);
            return;
        }

        Vector3 spawnPosition = castPoint.position;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && player.TryGetComponent(out Collider2D playerCollider)
            && playerCollider.enabled && TryGetComponent(out CapsuleCollider2D bossCollider))
        {
            spawnPosition.y = bossCollider.bounds.min.y + playerCollider.bounds.size.y;
        }

        // CastPoint's side sets the firing direction, independent of the player's position.
        float angle = castPoint.position.x < transform.position.x ? 180f : 0f;
        Quaternion rotation = Quaternion.Euler(0f, angle, 0f);
        Instantiate(projectilePrefab, spawnPosition, rotation);
    }
}
