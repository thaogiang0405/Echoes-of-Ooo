
using UnityEngine;

public class GhostHitboxDebug : MonoBehaviour
{
    [Header("Damage")]
    [SerializeField] private bool takeDamageOnHit = true;
    [SerializeField] private int damage = 1;
    [SerializeField] private int manaDamage = 3;

    private GhostReaperAI ghostAI;

    private void Awake()
    {
        ghostAI = GetComponentInParent<GhostReaperAI>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (ghostAI == null || !takeDamageOnHit)
            return;

        // Nhan sat thuong tu kiem
        if (other.CompareTag("PlayerSword"))
        {
            ghostAI.TakeDamage(Mathf.Max(1, damage));
            return;
        }

        // Nhan dien dan Mana
        Transform target = other.transform;

        while (target != null)
        {
            if (target.name == "ManaProjectile(Clone)" ||
                target.name == "ManaProjectile")
            {
                Debug.Log("GHOST: Bi Mana danh trung!");

                ghostAI.TakeDamage(
                    Mathf.Max(1, manaDamage)
                );

                Destroy(target.gameObject);
                return;
            }

            target = target.parent;
        }
    }
}
