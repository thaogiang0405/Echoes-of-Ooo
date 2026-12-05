using UnityEngine;

[RequireComponent(typeof(Animator))]
public class EclipseQueenAI : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField, Min(0f)] private float detectionRange = 8f;
    [SerializeField, Min(0f)] private float slashRange = 2.5f;
    [SerializeField, Min(0f)] private float attackCooldown = 1.2f;

    private Animator animator;
    private float idleTime;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (player == null || animator.GetBool("IsDead"))
            return;

        if (animator.IsInTransition(0) ||
            !animator.GetCurrentAnimatorStateInfo(0).IsName("Queen_Idle"))
        {
            idleTime = 0f;
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);
        if (distance > detectionRange)
        {
            idleTime = 0f;
            return;
        }

        idleTime += Time.deltaTime;
        if (idleTime < attackCooldown)
            return;

        idleTime = 0f;
        animator.SetTrigger(distance <= slashRange ? "Slash" : "Magic");
    }
}