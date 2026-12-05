using UnityEngine;

[RequireComponent(typeof(Animator))]
public class EclipseQueenAI : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField, Min(0f)] private float detectionRange = 16f;
    [SerializeField, Min(0f)] private float slashRange = 3.5f;
    [SerializeField, Min(0f)] private float slashHeightTolerance = 2f;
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

        Vector2 offset = player.position - transform.position;
        if (offset.sqrMagnitude > detectionRange * detectionRange)
        {
            idleTime = 0f;
            return;
        }

        if (Mathf.Abs(offset.x) > 0.05f)
            Face(Mathf.Sign(offset.x));

        idleTime += Time.deltaTime;
        if (idleTime < attackCooldown)
            return;

        idleTime = 0f;
        bool canSlash = Mathf.Abs(offset.x) <= slashRange &&
            Mathf.Abs(offset.y) <= slashHeightTolerance;
        animator.SetTrigger(canSlash ? "Slash" : "Magic");
    }

    private void Face(float direction)
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * direction;
        transform.localScale = scale;
    }

}
