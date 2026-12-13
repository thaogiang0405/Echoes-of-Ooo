using UnityEngine;

public sealed class ManaProjectileZombieHit : MonoBehaviour
{
    [SerializeField] private GameObject hitEffectPrefab;
    [SerializeField, Min(1)] private int damage = 1;

    private bool hasHit;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit || other.CompareTag("EnemyAttack"))
            return;

        var zombie = other.GetComponentInParent<ZombieAI>();
        var queen = other.GetComponentInParent<EclipseQueenHealth>();
        var dragon = other.GetComponentInParent<DragonBossHealth>();
        if (zombie == null && queen == null && dragon == null)
            return;

        hasHit = true;
        if (zombie != null)
            zombie.TakeDamage(damage);
        else if (queen != null)
            queen.TakeDamage(damage);
        else
            dragon.TakeDamage(damage);

        if (hitEffectPrefab != null)
            Instantiate(hitEffectPrefab, transform.position, transform.rotation);

        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
