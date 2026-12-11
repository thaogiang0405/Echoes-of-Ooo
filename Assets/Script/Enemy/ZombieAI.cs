
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
public class ZombieAI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform visual;
    [SerializeField] private GameObject attackHitbox;

    [Header("Detection")]
    [SerializeField] private float detectionRange = 4f;
    [SerializeField] private float loseRange = 8f;
    [SerializeField] private float riseDuration = 0.75f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float gravityScale = 3f;

    [Header("Attack")]
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private float attackHeightRange = 1.5f;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private float attackDuration = 0.6f;
    [SerializeField] private float hitDelay = 0.3f;
    [SerializeField] private float hitboxDuration = 0.2f;

    [Header("Health")]
    [SerializeField] private int maxHealth = 3;

    [Header("Death")]
    [SerializeField] private float deathDuration = 1.2f;
    [SerializeField] private float deathHoldTime = 0.2f;
    [SerializeField] private float fadeDuration = 0.8f;

    [Header("Facing")]
    [SerializeField] private bool faceRightByDefault = true;

    [Header("Debug")]
    [SerializeField] private bool showDebug = true;

    private Rigidbody2D rb;
    private CapsuleCollider2D bodyCollider;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private int currentHealth;
    private int facingDirection = 1;

    private bool hasRisen;
    private bool isRising;
    private bool isAttacking;
    private bool isDead;

    private float nextAttackTime;
    private string currentAnimation;

    private Vector3 originalVisualScale;
    private Vector3 originalHitboxPosition;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<CapsuleCollider2D>();

        rb.freezeRotation = true;
        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;

        bodyCollider.isTrigger = false;
        bodyCollider.enabled = false;

        if (visual == null)
            visual = transform.Find("Visual");

        if (visual != null)
        {
            animator = visual.GetComponent<Animator>();
            spriteRenderer = visual.GetComponent<SpriteRenderer>();
            originalVisualScale = visual.localScale;
        }

        if (attackHitbox == null)
        {
            Transform hitbox = transform.Find("AttackHitbox");

            if (hitbox != null)
                attackHitbox = hitbox.gameObject;
        }

        if (attackHitbox != null)
        {
            originalHitboxPosition =
                attackHitbox.transform.localPosition;

            attackHitbox.SetActive(false);
        }

        if (animator == null || spriteRenderer == null)
        {
            Debug.LogError(
                "ZOMBIE: Thieu Animator hoac SpriteRenderer!",
                this
            );

            enabled = false;
            return;
        }

        currentHealth = Mathf.Max(1, maxHealth);

        spriteRenderer.enabled = false;
        animator.enabled = false;
    }

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }
    }

    private void IgnorePlayerCollision()
    {
        if (player == null || bodyCollider == null ||
            !bodyCollider.enabled)
            return;

        Collider2D[] playerColliders =
            player.GetComponentsInChildren<Collider2D>(true);

        foreach (Collider2D col in playerColliders)
        {
            // Giu nguyen va cham voi kiem va cac Trigger.
            if (col != null && col.enabled &&
                col.gameObject.activeInHierarchy && !col.isTrigger)
            {
                Physics2D.IgnoreCollision(bodyCollider, col, true);
            }
        }
    }

    private void FixedUpdate()
    {
        if (isDead || isRising || isAttacking)
            return;

        if (player == null)
        {
            StopMoving();

            if (hasRisen)
                PlayAnimation("Zombie_Idle");

            return;
        }

        Vector2 offset = player.position - transform.position;
        float distance = offset.magnitude;

        // Phat hien Player va chui len
        if (!hasRisen)
        {
            if (distance <= detectionRange)
            {
                Face(offset.x);
                StartCoroutine(RiseRoutine());
            }

            return;
        }

        // Player di qua xa
        if (distance > loseRange)
        {
            StopMoving();
            PlayAnimation("Zombie_Idle");
            return;
        }

        Face(offset.x);

        bool inAttackRange =
            Mathf.Abs(offset.x) <= attackRange &&
            Mathf.Abs(offset.y) <= attackHeightRange;

        // Tan cong Player
        if (inAttackRange)
        {
            StopMoving();

            if (Time.time >= nextAttackTime)
            {
                StartCoroutine(AttackRoutine());
            }
            else
            {
                PlayAnimation("Zombie_Idle");
            }

            return;
        }

        // Di bo duoi theo Player
        rb.linearVelocity = new Vector2(
            facingDirection * moveSpeed,
            rb.linearVelocity.y
        );

        PlayAnimation("Zombie_Walk");
    }

    private IEnumerator RiseRoutine()
    {
        isRising = true;

        spriteRenderer.enabled = true;
        animator.enabled = true;

        rb.linearVelocity = Vector2.zero;

        PlayAnimation("Zombie_Rise", true);

        if (showDebug)
            Debug.Log("ZOMBIE: Dang chui len!", this);

        yield return new WaitForSeconds(riseDuration);

        if (isDead)
            yield break;

        bodyCollider.enabled = true;

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = gravityScale;

        // Chi bo qua va cham vat ly giua than Zombie va Player.
        IgnorePlayerCollision();

        hasRisen = true;
        isRising = false;

        PlayAnimation("Zombie_Idle", true);
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;

        nextAttackTime = Time.time +
            Mathf.Max(attackCooldown, attackDuration);

        StopMoving();

        if (player != null)
            Face(player.position.x - transform.position.x);

        PlayAnimation("Zombie_Attack", true);

        if (showDebug)
            Debug.Log("ZOMBIE: Bat dau tan cong!", this);

        // Doi den frame tan cong
        yield return new WaitForSeconds(hitDelay);

        if (!isDead && attackHitbox != null)
        {
            attackHitbox.SetActive(true);

            if (showDebug)
                Debug.Log("ZOMBIE: Bat AttackHitbox!", this);
        }

        yield return new WaitForSeconds(hitboxDuration);

        DisableAttackHitbox();

        float remaining = Mathf.Max(
            0f,
            attackDuration - hitDelay - hitboxDuration
        );

        yield return new WaitForSeconds(remaining);

        if (isDead)
            yield break;

        isAttacking = false;

        PlayAnimation("Zombie_Idle", true);
    }

    private void DisableAttackHitbox()
    {
        if (attackHitbox != null)
            attackHitbox.SetActive(false);
    }

    // Nhan sat thuong giong EclipseQueenHealth
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead || !hasRisen)
            return;

        if (other.CompareTag("PlayerSword"))
        {
            TakeDamage(1);

            if (showDebug)
                Debug.Log("ZOMBIE: Bi kiem danh trung!", this);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || !hasRisen || damage <= 0)
            return;

        currentHealth = Mathf.Max(
            0,
            currentHealth - damage
        );

        if (showDebug)
        {
            Debug.Log(
                $"ZOMBIE: HP = {currentHealth}/{maxHealth}",
                this
            );
        }

        if (currentHealth <= 0)
            Die();
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        isAttacking = false;
        isRising = false;

        StopAllCoroutines();

        DisableAttackHitbox();

        // Khoa vat ly truoc khi tat Collider
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.gravityScale = 0f;

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;

        bodyCollider.enabled = false;

        // Phat animation chet
        spriteRenderer.enabled = true;
        animator.enabled = true;
        animator.speed = 1f;

        PlayAnimation("Zombie_Death", true);

        if (showDebug)
        {
            Debug.Log(
                "ZOMBIE: Dang chay animation chet!",
                this
            );
        }

        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        // Doi Animator cap nhat state
        yield return null;

        float elapsed = 0f;
        float timeout = Mathf.Max(5f, deathDuration);

        // Doi animation Death chay het
        while (elapsed < timeout)
        {
            AnimatorStateInfo state =
                animator.GetCurrentAnimatorStateInfo(0);

            if (state.IsName("Zombie_Death") &&
                state.normalizedTime >= 1f)
            {
                break;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Giu nguyen frame cuoi
        animator.speed = 0f;

        yield return new WaitForSeconds(deathHoldTime);

        // Mo dan
        Color originalColor = spriteRenderer.color;
        elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float alpha = Mathf.Lerp(
                originalColor.a,
                0f,
                elapsed / Mathf.Max(0.01f, fadeDuration)
            );

            spriteRenderer.color = new Color(
                originalColor.r,
                originalColor.g,
                originalColor.b,
                alpha
            );

            yield return null;
        }

        spriteRenderer.color = new Color(
            originalColor.r,
            originalColor.g,
            originalColor.b,
            0f
        );

        Destroy(gameObject);
    }

    private void Face(float direction)
    {
        if (Mathf.Abs(direction) < 0.01f)
            return;

        facingDirection = direction > 0f ? 1 : -1;

        if (visual != null)
        {
            Vector3 scale = originalVisualScale;

            scale.x = Mathf.Abs(originalVisualScale.x) *
                facingDirection *
                (faceRightByDefault ? 1f : -1f);

            visual.localScale = scale;
        }

        if (attackHitbox != null)
        {
            Vector3 position = originalHitboxPosition;

            position.x =
                Mathf.Abs(originalHitboxPosition.x) *
                facingDirection;

            attackHitbox.transform.localPosition = position;
        }
    }

    private void StopMoving()
    {
        if (rb == null)
            return;

        rb.linearVelocity = new Vector2(
            0f,
            rb.linearVelocity.y
        );
    }

    private void PlayAnimation(
        string animationName,
        bool restart = false
    )
    {
        if (animator == null)
            return;

        if (!restart && currentAnimation == animationName)
            return;

        currentAnimation = animationName;

        animator.Play(animationName, 0, 0f);
    }

    private void OnDisable()
    {
        DisableAttackHitbox();
    }

    [ContextMenu("Test Zombie Death")]
    private void TestZombieDeath()
    {
        if (Application.isPlaying && hasRisen)
            Die();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );

        Gizmos.color = Color.cyan;

        Gizmos.DrawWireSphere(
            transform.position,
            loseRange
        );

        Gizmos.color = Color.red;

        Gizmos.DrawWireCube(
            transform.position,
            new Vector3(
                attackRange * 2f,
                attackHeightRange * 2f,
                0f
            )
        );
    }
}
