using UnityEngine;

[RequireComponent(typeof(Animator))]
public class DragonBossAI : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField, Min(0f)] private float breathRange = 5f;
    [SerializeField, Min(0f)] private float heightTolerance = 2f;
    [SerializeField, Min(0f)] private float attackCooldown = 2f;

    private static readonly int Idle = Animator.StringToHash("Dragon_Idle");
    private static readonly int Breathe = Animator.StringToHash("Breathe");
    private static readonly int IsDead = Animator.StringToHash("IsDead");

    private Animator animator;
    private float nextAttackTime;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (player == null || animator.GetBool(IsDead) ||
            Time.time < nextAttackTime || animator.IsInTransition(0))
        {
            return;
        }

        if (animator.GetCurrentAnimatorStateInfo(0).shortNameHash != Idle)
            return;

        Vector2 offset = player.position - transform.position;
        if (Mathf.Abs(offset.x) > breathRange ||
            Mathf.Abs(offset.y) > heightTolerance)
        {
            return;
        }

        if (Mathf.Abs(offset.x) > 0.05f)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(offset.x);
            transform.localScale = scale;
        }

        animator.SetTrigger(Breathe);
        nextAttackTime = Time.time + attackCooldown;
    }
}