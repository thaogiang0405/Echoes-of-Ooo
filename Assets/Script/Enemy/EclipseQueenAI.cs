using UnityEngine;

[RequireComponent(typeof(Animator))]
public class EclipseQueenAI : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Ranges")]
    [SerializeField, Min(0f)] private float detectionRange = 16f;
    [SerializeField, Min(0f)] private float magicRange = 9f;
    [SerializeField, Min(0f)] private float slashRange = 3.5f;
    [SerializeField, Min(0f)] private float slashHeightTolerance = 2f;

    [Header("Movement and Attack")]
    [SerializeField, Min(0f)] private float moveSpeed = 3f;
    [SerializeField, Min(0f)] private float attackCooldown = 1.2f;

    private Animator animator;
    private float nextAttackTime;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (player == null || animator.GetBool("IsDead"))
        {
            SetRunning(false);
            return;
        }

        // Chỉ quyết định hành vi khi đang Idle hoặc Run.
        // Không di chuyển trong lúc đánh, bị thương hoặc chết.
        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

        if (animator.IsInTransition(0))
            return;

        bool canAct = state.IsName("Queen_Idle") ||
                      state.IsName("Queen_Run");

        if (!canAct)
        {
            SetRunning(false);
            return;
        }

        Vector2 offset = player.position - transform.position;
        float distance = offset.magnitude;
        float horizontalDistance = Mathf.Abs(offset.x);

        if (distance > detectionRange)
        {
            SetRunning(false);
            return;
        }

        if (horizontalDistance > 0.05f)
            Face(Mathf.Sign(offset.x));

        bool canSlash =
            horizontalDistance <= slashRange &&
            Mathf.Abs(offset.y) <= slashHeightTolerance;

        if (canSlash)
        {
            SetRunning(false);
            TryAttack("Slash");
            return;
        }

        // Xa hoặc khác độ cao quá nhiều thì dùng quả cầu.
        bool shouldUseMagic =
            distance >= magicRange ||
            Mathf.Abs(offset.y) > slashHeightTolerance;

        if (shouldUseMagic)
        {
            SetRunning(false);
            TryAttack("Magic");
            return;
        }

        // Đuổi theo theo trục X, giữ nguyên độ cao hiện tại.
        SetRunning(true);

        Vector3 position = transform.position;
        float remainingDistance =
            Mathf.Max(0f, horizontalDistance - slashRange);

        float step = Mathf.Min(
            moveSpeed * Time.deltaTime,
            remainingDistance
        );

        position.x += Mathf.Sign(offset.x) * step;
        transform.position = position;
    }

    private void TryAttack(string triggerName)
    {
        if (Time.time < nextAttackTime)
            return;

        animator.ResetTrigger("Slash");
        animator.ResetTrigger("Magic");
        animator.SetTrigger(triggerName);

        nextAttackTime = Time.time + attackCooldown;
    }

    private void SetRunning(bool value)
    {
        animator.SetBool("IsRunning", value);
    }

    private void Face(float direction)
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * direction;
        transform.localScale = scale;
    }
}