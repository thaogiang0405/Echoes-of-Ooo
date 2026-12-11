using UnityEngine;

[RequireComponent(typeof(Animator))]
public class EclipseQueenHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 8;

    private static readonly int Hurt = Animator.StringToHash("Hurt");
    private static readonly int IsDead = Animator.StringToHash("IsDead");
    private static readonly int Idle = Animator.StringToHash("Queen_Idle");

    private Animator animator;
    private EclipseQueenSlash slash;
    private CapsuleCollider2D hurtbox;
    private int currentHealth;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        slash = GetComponent<EclipseQueenSlash>();
        hurtbox = GetComponent<CapsuleCollider2D>();
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || currentHealth <= 0)
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);
        Debug.Log($"Eclipse Queen HP: {currentHealth}/{maxHealth}", this);
        if (currentHealth == 0)
        {
            Die();
            return;
        }

        if (!animator.IsInTransition(0) && animator.GetCurrentAnimatorStateInfo(0).shortNameHash == Idle)
            animator.SetTrigger(Hurt);
    }

    private void Die()
    {
        if (slash != null)
            slash.DisableSlashHitbox();

        if (hurtbox != null)
            hurtbox.enabled = false;

        animator.ResetTrigger(Hurt);
        animator.SetBool(IsDead, true);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerSword"))
            TakeDamage(1);
    }
}
