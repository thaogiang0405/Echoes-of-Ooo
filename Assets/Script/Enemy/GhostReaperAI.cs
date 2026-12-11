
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
    [SerializeField] private float hoverOffsetY = 1f;

    [Header("Attack")]
    [SerializeField] private float attackRange = 2.8f;
    [SerializeField] private float minAttackDistance = 1.8f;
    [SerializeField] private float attackHeightRange = 1.5f;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private float attackDuration = 0.5f;
    [SerializeField] private float hitDelay = 0.25f;
    [SerializeField] private int attackDamage = 1;

    [Header("Health")]
    [SerializeField] private int maxHealth = 3;

    [Header("Facing")]
    [SerializeField] private bool faceRightByDefault = true;
    [SerializeField] private bool reverseAttackFacing = false;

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

        // Khong phat hien Player thi tuan tra
        if (!isChasing)
        {
            Patrol();
            return;
        }

        float dx = playerPosition.x - myPosition.x;
        float dy = playerPosition.y - myPosition.y;

        // Quay mat ve phia Player
        if (Mathf.Abs(dx) > 0.05f)
        {
            UpdateFacing(dx > 0f ? 1 : -1);
        }

        // Neu Player qua gan thi lui ra
        if (Mathf.Abs(dx) < minAttackDistance)
        {
            ChasePlayer();
            return;
        }

        // Chi tan cong khi dung khoang cach
        if (Mathf.Abs(dx) >= minAttackDistance &&
            Mathf.Abs(dx) <= attackRange &&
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

    // ==============================
    // TUAN TRA
    // ==============================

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

    // ==============================
    // TRUY DUOI VA GIU KHOANG CACH
    // ==============================

    private void ChasePlayer()
    {
        if (player == null)
            return;

        float dx = player.position.x - rb.position.x;

        if (Mathf.Abs(dx) > 0.05f)
        {
            UpdateFacing(dx > 0f ? 1 : -1);
        }

        // Khoang cach dung chem Player
        float standDistance =
            (minAttackDistance + attackRange) * 0.5f;

        // Bay den ben canh Player,
        // khong bay thang vao nguoi Player
        Vector2 target = new Vector2(
            player.position.x -
            facingDirection * standDistance,

            player.position.y + hoverOffsetY
        );

        Vector2 next = Vector2.MoveTowards(
            rb.position,
            target,
            Mathf.Max(0f, chaseSpeed) *
            Time.fixedDeltaTime
        );

        rb.MovePosition(next);

        SetMoving(true);
    }

    // ==============================
    // TAN CONG
    // ==============================

    private IEnumerator AttackRoutine()
    {
        if (isDead || isAttacking)
            yield break;

        isAttacking = true;
        SetMoving(false);

        // Xac dinh huong Player truoc khi chem
        if (player != null)
        {
            float dx =
                player.position.x - rb.position.x;

            if (Mathf.Abs(dx) > 0.05f)
            {
                facingDirection = dx > 0f ? 1 : -1;
            }
        }

        UpdateFacing(facingDirection);

        // Chay animation Attack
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

            // Chi gay sat thuong khi Player
            // nam trong tam danh va dung huong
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

        // Doi animation tan cong ket thuc
        yield return new WaitForSeconds(
            Mathf.Max(0f, duration - delay)
        );

        if (isDead)
            yield break;

        isAttacking = false;

        UpdateFacing(facingDirection);

        nextAttackTime = Time.time +
            Mathf.Max(0f, attackCooldown);
    }

    // ==============================
    // XU LY HUONG QUAY
    // ==============================

    private void UpdateFacing(int direction)
    {
        if (direction == 0)
            return;

        facingDirection = direction;

        if (spriteRenderer == null)
            return;

        bool flip = faceRightByDefault
            ? direction < 0
            : direction > 0;

        if (isAttacking && reverseAttackFacing)
        {
            flip = !flip;
        }

        spriteRenderer.flipX = flip;
    }

    private void LateUpdate()
    {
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

    // ==============================
    // NHAN SAT THUONG
    // ==============================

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

    // ==============================
    // XU LY KHI GHOST CHET
    // ==============================

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        isAttacking = false;

        StopAllCoroutines();

        UpdateFacing(facingDirection);

        if (bodyCollider != null)
        {
            bodyCollider.enabled = false;
        }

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

        StartCoroutine(DestroyAfterDeath());
    }

    private IEnumerator DestroyAfterDeath()
    {
        float timeout = 2f;

        // Doi Animator vao Ghost_Death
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

        // Doi animation Death chay het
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

    // ==============================
    // TEST DEATH
    // ==============================

    [ContextMenu("Test Death")]
    private void TestDeath()
    {
        if (Application.isPlaying)
        {
            TakeDamage(maxHealth);
        }
    }

    // ==============================
    // HIEN THI PHAM VI TRONG SCENE
    // ==============================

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

        // Pham vi phat hien Player
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );

        // Pham vi tan cong toi da
        Gizmos.color = Color.red;

        Gizmos.DrawLine(
            transform.position +
            Vector3.left * attackRange,
            transform.position +
            Vector3.right * attackRange
        );

        // Khoang cach tan cong toi thieu
        Gizmos.color = Color.green;

        Gizmos.DrawLine(
            transform.position +
            Vector3.left * minAttackDistance,
            transform.position +
            Vector3.right * minAttackDistance
        );
    }
}
