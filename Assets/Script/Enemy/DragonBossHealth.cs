using UnityEngine;

[RequireComponent(typeof(Animator))]
public class DragonBossHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 8;
    [SerializeField] private GameObject flame;

    private static readonly int Idle = Animator.StringToHash("Dragon_Idle");
    private static readonly int Walk = Animator.StringToHash("Dragon_Walk");
    private static readonly int Hurt = Animator.StringToHash("Hurt");
    private static readonly int IsDead = Animator.StringToHash("IsDead");
    private static readonly int Breathe = Animator.StringToHash("Breathe");

    private Animator animator;
    private int currentHealth;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        currentHealth = maxHealth;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (currentHealth <= 0 || !other.CompareTag("PlayerSword"))
            return;

        currentHealth--;
        Debug.Log($"Dragon HP: {currentHealth}/{maxHealth}", this);

        if (currentHealth == 0)
        {
            animator.ResetTrigger(Breathe);
            animator.ResetTrigger(Hurt);
            animator.SetBool(IsDead, true);

            if (flame != null)
                flame.SetActive(false);

            return;
        }

        int state = animator.GetCurrentAnimatorStateInfo(0).shortNameHash;
        if (state == Idle || state == Walk)
            animator.SetTrigger(Hurt);
    }
}
