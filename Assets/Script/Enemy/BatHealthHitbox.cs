using UnityEngine;

public class BatHealthHitbox : MonoBehaviour
{
    [SerializeField] private int swordDamage = 1;

    private BatAI batAI;

    private void Awake()
    {
        batAI = GetComponentInParent<BatAI>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (batAI == null)
            return;

        if (other.CompareTag("PlayerSword"))
        {
            batAI.TakeDamage(swordDamage);
        }
    }
}