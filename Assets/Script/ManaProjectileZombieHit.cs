using UnityEngine;

public sealed class ManaProjectileZombieHit : MonoBehaviour
{
    [SerializeField] private GameObject hitEffectPrefab;

    private bool hasHitZombie;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHitZombie || !other.TryGetComponent<ZombieAI>(out var zombie))
            return;

        hasHitZombie = true;
        zombie.TakeDamage(1);

        if (hitEffectPrefab != null)
            Instantiate(hitEffectPrefab, transform.position, transform.rotation);

        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
