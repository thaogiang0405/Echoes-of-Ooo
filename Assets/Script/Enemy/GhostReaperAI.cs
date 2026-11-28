
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
public class GhostReaperAI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform visual;

    [Header("Patrol")]
    [SerializeField] private float patrolDistance = 3f;
    [SerializeField] private float patrolSpeed = 1.2f;
    [SerializeField] private float waitAtEdge = 0.5f;

    [Header("Chase")]
    [SerializeField] private float detectionRange = 8f;
    [SerializeField] private float chaseSpeed = 2.5f;
    [SerializeField] private float loseTargetTime = 1.5f;
    [SerializeField] private float hoverOffsetY = 0.5f;

    [Header("Attack")]
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private float attackHeightRange = 1.5f;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private float attackDuration = 0.5f;
    [SerializeField] private float hitDelay = 0.25f;
    [SerializeField] private int attackDamage = 1;

    [Header("Health")]
    [SerializeField] private int maxHealth = 3;

    [Header("Facing")]
    [SerializeField] private bool faceRightByDefault = false;

    // Chi dao huong hinh khi chem
    [SerializeField] private bool reverseAttackFacing = true;

    private Rigidbody2D rb;
    private CircleCollider2D bodyCollider;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private Vector2 patrolCenter;

    private int patrolDirection = 1;
    private int facingDirection = 1;
    private int currentHealth;

    private float edgeWaitTimer;
    private float loseTimer;
    private float nextAttackTime;

    private bool isChasing;
    private bool isAttacking;
    private bool isDead;

    private static readonly int IsMovingHash =
        Animator.StringToHash("IsMoving");

    private static readonly int AttackHash =
        Animator.StringToHash("Attack");

    private static readonly int DieHash =
        Animator.StringToHash("Die");

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<CircleCollider2D>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        bodyCollider.isTrigger = true;

        // Animator va SpriteRenderer tren Visual
        if (visual == null)
            visual = transform.Find("Visual");

        if (visual != null)
        {
            animator = visual.GetComponent<Animator>();
            spriteRenderer =
                visual.GetComponent<SpriteRenderer>();
        }

        if (animator == null)
        {
            Debug.LogError(
                "GHOST: Khong tim thay Animator tren Visual!",
                this
            );
        }

        currentHealth = Mathf.Max(1, maxHealth);
    }

    private void Start()
    {
        patrolCenter = rb.position;
        patrolDirection = 1;

        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        if (player == null)
        {
            Debug.LogWarning(
                "GHOST: Khong tim thay Player!",
                this
            );
        }

        UpdateFacing(patrolDirection);
        SetMoving(true);
    }

    private void FixedUpdate()
    {
        if (isDead || isAttacking)
            return;

        if (player == null)
        {
            isChasing = false;
            Patrol();
            return;
        }

        Vector2 myPosition = rb.position;
        Vector2 playerPosition = player.position;

        float distance = Vector2.Distance(
            myPosition,
            playerPosition
        );

        // Phat hien Player
        if (distance <= detectionRange)
        {
            isChasing = true;
            loseTimer = Mathf.Max(0f, loseTargetTime);
        }
        else if (isChasing)
        {
            loseTimer -= Time.fixedDeltaTime;

            if (loseTimer <= 0f)
                isChasing = false;
        }

        if (!isChasing)
        {
            Patrol();
            return;
        }

        float dx = playerPosition.x - myPosition.x;
        float dy = playerPosition.y - myPosition.y;

        // Quay ve Player khi duoi theo
        if (Mathf.Abs(dx) > 0.05f)
        {
            UpdateFacing(dx > 0f ? 1 : -1);
        }

        // Du gan moi tan cong
        if (Mathf.Abs(dx) <= attackRange &&
            Mathf.Abs(dy) <= attackHeightRange)
        {
            SetMoving(false);

            if (Time.time >= nextAttackTime)
            {
                StartCoroutine(AttackRoutine());
            }

            return;
        }

        ChasePlayer();
    }

    private void Patrol()
    {
        if (edgeWaitTimer > 0f)
        {
            edgeWaitTimer -= Time.fixedDeltaTime;
            SetMoving(false);
            return;
        }

        float distance = Mathf.Max(0f, patrolDistance);

        float targetX = patrolCenter.x +
            patrolDirection * distance;

        Vector2 target = new Vector2(
            targetX,
            patrolCenter.y
        );

        Vector2 next = Vector2.MoveTowards(
            rb.position,
            target,
            Mathf.Max(0f, patrolSpeed) *
            Time.fixedDeltaTime
        );

        rb.MovePosition(next);

        UpdateFacing(patrolDirection);
        SetMoving(true);

        if (Vector2.Distance(next, target) <= 0.02f)
        {
            patrolDirection *= -1;

            edgeWaitTimer =
                Mathf.Max(0f, waitAtEdge);

            SetMoving(false);
        }
    }

    private void ChasePlayer()
    {
        if (player == null)
            return;

        Vector2 target = new Vector2(
            player.position.x,
            player.position.y + hoverOffsetY
        );

        Vector2 next = Vector2.MoveTowards(
            rb.position,
            target,
            Mathf.Max(0f, chaseSpeed) *
            Time.fixedDeltaTime
        );

        rb.MovePosition(next);

        float dx =
            player.position.x - rb.position.x;

        if (Mathf.Abs(dx) > 0.05f)
        {
            UpdateFacing(dx > 0f ? 1 : -1);
        }

        SetMoving(true);
    }

    private IEnumerator AttackRoutine()
    {
        if (isDead || isAttacking)
            yield break;

        isAttacking = true;
        SetMoving(false);

        // Xac dinh Player dang o ben nao
        if (player != null)
        {
            float dx =
                player.position.x - rb.position.x;

            if (Mathf.Abs(dx) > 0.05f)
            {
                facingDirection = dx > 0f ? 1 : -1;
            }
        }

        // DAO HUONG RIENG CHO ANIMATION ATTACK
        UpdateFacing(facingDirection);

        if (animator != null)
        {
            animator.ResetTrigger(AttackHash);
            animator.SetTrigger(AttackHash);
        }

        Debug.Log("GHOST: Dang chem Player!");

        float duration = Mathf.Max(
            0.01f,
            attackDuration
        );

        float delay = Mathf.Clamp(
            hitDelay,
            0f,
            duration
        );

        // Doi den frame gay sat thuong
        yield return new WaitForSeconds(delay);

        if (!isDead && player != null)
        {
            float dx =
                player.position.x - rb.position.x;

            float dy =
                player.position.y - rb.position.y;

            bool playerInFront =
                Mathf.Abs(dx) < 0.1f ||
                Mathf.Sign(dx) == facingDirection;

            if (Mathf.Abs(dx) <= attackRange &&
                Mathf.Abs(dy) <= attackHeightRange &&
                playerInFront)
            {
                player.SendMessage(
                    "TakeDamage",
                    attackDamage,
                    SendMessageOptions.DontRequireReceiver
                );

                Debug.Log(
                    "GHOST: Don chem trung Player!"
                );
            }
        }

        // Doi animation chem ket thuc
        yield return new WaitForSeconds(
            Mathf.Max(0f, duration - delay)
        );

        if (isDead)
            yield break;

        // KET THUC ATTACK
        isAttacking = false;

        // Tra huong sprite ve binh thuong
        UpdateFacing(facingDirection);

        nextAttackTime = Time.time +
            Mathf.Max(0f, attackCooldown);
    }

    private void UpdateFacing(int direction)
    {
        if (direction == 0)
            return;

        facingDirection = direction;

        if (spriteRenderer == null)
            return;

        // Huong binh thuong cho Idle va Run
        bool flip = faceRightByDefault
            ? direction < 0
            : direction > 0;

        // Dao huong rieng Attack
        if (isAttacking && reverseAttackFacing)
        {
            flip = !flip;
        }

        spriteRenderer.flipX = flip;
    }

    private void LateUpdate()
    {
        // Dam bao sprite giu dung huong
        // neu Animator cap nhat hinh trong frame
        if (isDead || spriteRenderer == null)
            return;

        UpdateFacing(facingDirection);
    }

    private void SetMoving(bool moving)
    {
        if (animator != null && !isDead)
        {
            animator.SetBool(
                IsMovingHash,
                moving
            );
        }
    }

    // Nhan sat thuong tu kiem Player
    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
            return;

        currentHealth = Mathf.Max(
            0,
            currentHealth - damage
        );

        Debug.Log(
            "GHOST: HP = " + currentHealth
        );

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        isAttacking = false;

        StopAllCoroutines();

        // Khong giu huong dao cua Attack
        UpdateFacing(facingDirection);

        if (bodyCollider != null)
        {
            bodyCollider.enabled = false;
        }

        // Tat hitbox tan cong
        Transform attackHitbox =
            transform.Find("AttackHitbox");

        if (attackHitbox != null)
        {
            attackHitbox.gameObject.SetActive(false);
        }

        if (animator == null)
        {
            Debug.LogError(
                "GHOST: Visual khong co Animator!",
                this
            );

            Destroy(gameObject);
            return;
        }

        animator.ResetTrigger(AttackHash);
        animator.SetBool(IsMovingHash, false);
        animator.SetTrigger(DieHash);

        Debug.Log("GHOST: Da chet!");

        // Death chay het roi moi xoa
        StartCoroutine(DestroyAfterDeath());
    }

    private IEnumerator DestroyAfterDeath()
    {
        // Doi Animator vao Ghost_Death
        float timeout = 2f;

        while (timeout > 0f)
        {
            if (animator == null)
                yield break;

            AnimatorStateInfo state =
                animator.GetCurrentAnimatorStateInfo(0);

            if (state.IsName("Ghost_Death"))
                break;

            timeout -= Time.deltaTime;
            yield return null;
        }

        if (timeout <= 0f)
        {
            Debug.LogWarning(
                "GHOST: Khong vao state Ghost_Death. " +
                "Kiem tra Trigger Die va Animator!",
                this
            );

            yield break;
        }

        // Doi Death phat het mot luot
        while (animator != null)
        {
            AnimatorStateInfo state =
                animator.GetCurrentAnimatorStateInfo(0);

            if (state.IsName("Ghost_Death") &&
                state.normalizedTime >= 1f &&
                !animator.IsInTransition(0))
            {
                Destroy(gameObject);
                yield break;
            }

            yield return null;
        }
    }

    [ContextMenu("Test Death")]
    private void TestDeath()
    {
        if (Application.isPlaying)
        {
            TakeDamage(maxHealth);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 center = Application.isPlaying
            ? new Vector3(
                patrolCenter.x,
                patrolCenter.y,
                transform.position.z
            )
            : transform.position;

        float distance = Mathf.Max(
            0f,
            patrolDistance
        );

        // Duong tuan tra
        Gizmos.color = Color.cyan;

        Vector3 left = center +
            Vector3.left * distance;

        Vector3 right = center +
            Vector3.right * distance;

        Gizmos.DrawLine(left, right);

        Gizmos.DrawWireSphere(left, 0.15f);
        Gizmos.DrawWireSphere(right, 0.15f);

        // Pham vi phat hien
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );

        // Tam danh
        Gizmos.color = Color.red;

        Gizmos.DrawLine(
            transform.position +
            Vector3.left * attackRange,
            transform.position +
            Vector3.right * attackRange
        );
    }
}
