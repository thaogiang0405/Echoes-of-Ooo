using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BatAI : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Transform player;

    [Header("Patrol")]
    [SerializeField] private float patrolRange = 2f;
    [SerializeField] private float patrolSpeed = 1.2f;
    [SerializeField] private float hoverHeight = 0.25f;
    [SerializeField] private float hoverSpeed = 2f;

    [Header("Chase")]
    [SerializeField] private float detectionRange = 4f;
    [SerializeField] private float loseRange = 8f;
    [SerializeField] private float loseDelay = 3f;
    [SerializeField] private float chaseSpeed = 2.5f;

    [Header("Flying Height")]
    [SerializeField] private float chaseHeight = 1.1f;
    [SerializeField] private float minGroundClearance = 0.7f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Attack")]
    [SerializeField] private GameObject attackHitbox;
    [SerializeField] private float attackRange = 0.8f;
    [SerializeField] private float diveSpeed = 8f;
    [SerializeField] private float biteHeight = 0.15f;
    [SerializeField] private float sideGap = 0.45f;
    [SerializeField] private float diveTimeout = 0.6f;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float attackHitDelay = 0.1f;
    [SerializeField] private float hitboxDuration = 0.3f;
    [SerializeField] private float attackDuration = 0.5f;

    [Header("Health")]
    [SerializeField] private int maxHealth = 30;
    [SerializeField] private float deathDuration = 1f;

    [Header("Debug")]
    [SerializeField] private bool showDebug = true;
    [Header("Audio")]
    [SerializeField] private AudioSource patrolSound;
    [SerializeField] private AudioSource attackSound;
    [SerializeField] private AudioSource deathSound;

    [SerializeField] private float patrolVolume = 0.15f;
    [SerializeField] private float attackVolume = 0.5f;
    [SerializeField] private float deathVolume = 0.4f;

    [SerializeField] private float minSoundDistance = 2f;
    [SerializeField] private float maxSoundDistance = 12f;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private Vector2 homePosition;
    private int currentHealth;

    private float nextAttackTime;
    private float nextDebugTime;
    private float lostPlayerTimer;

    private bool isAttacking;
    private bool isChasing;
    private bool isDead;
    private bool deathAudioPlayed;

    private Coroutine attackRoutine;
    private Collider2D playerBody;
    private float attackSide = 1f;

    private Bounds PlayerBounds()
    {
        if (playerBody == null && player != null)
        {
            foreach (var c in player.GetComponentsInChildren<Collider2D>())
                if (!c.isTrigger && c.enabled) { playerBody = c; break; }
        }
        return playerBody != null ? playerBody.bounds : new Bounds(player.position + Vector3.up * 0.8f, new Vector3(0.8f, 1.6f, 0f));
    }

    private Vector2 ChaseTarget()
    {
        Bounds b = PlayerBounds();
        float dx = rb.position.x - b.center.x;
        if (Mathf.Abs(dx) > 0.1f) attackSide = Mathf.Sign(dx);
        return new Vector2(b.center.x + attackSide * (b.extents.x + sideGap), b.max.y + chaseHeight);
    }

    private Vector2 BiteTarget()
{
    Bounds b = PlayerBounds();

    return new Vector2(
        b.center.x + attackSide * (b.extents.x + sideGap),
        b.max.y + biteHeight
    );
}
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        ConfigureAudio(patrolSound, true);
        ConfigureAudio(attackSound, false);
        ConfigureAudio(deathSound, false);
        if (patrolSound != null) patrolSound.volume = 0f;

        if (attackHitbox != null)
        {
            attackHitbox.SetActive(false);
        }
        else
        {
            Debug.LogWarning(
                "BAT: Chua gan AttackHitbox!",
                this
            );
        }
    }

    private void Start()
    {
        homePosition = rb.position;
        currentHealth = maxHealth;

        if (showDebug)
        {
            Debug.Log("BAT AI DA CHAY!", this);
        }

        if (player == null)
        {
            Debug.LogError(
                "BAT: Chua gan Player trong Inspector!",
                this
            );
        }

        if (groundLayer.value == 0)
        {
            Debug.LogWarning(
                "BAT: Chua chon Ground Layer!",
                this
            );
        }
    }

    private void ConfigureAudio(AudioSource source, bool loop)
    {
        if (source == null) return;
        source.playOnAwake = false;
        source.loop = loop;
        source.spatialBlend = 0f;
        source.Stop();
    }

    private float SoundFactor()
    {
        if (player == null) return 0f;
        float distance = Vector2.Distance(transform.position, PlayerBounds().center);
        float min = Mathf.Max(0f, minSoundDistance);
        float max = Mathf.Max(min + 0.01f, maxSoundDistance);
        return 1f - Mathf.InverseLerp(min, max, distance);
    }

    private void Update()
    {
        if (isDead) return;
        float factor = SoundFactor();
        if (patrolSound != null)
        {
            patrolSound.volume = Mathf.MoveTowards(patrolSound.volume,
                isAttacking ? 0f : Mathf.Clamp01(patrolVolume * factor),
                2f * Time.deltaTime);
            if (!isAttacking && factor > 0f && patrolSound.clip != null)
            {
                if (!patrolSound.isPlaying) patrolSound.Play();
            }
            else if (patrolSound.volume <= 0.001f)
                patrolSound.Stop();
        }
        if (attackSound != null)
            attackSound.volume = Mathf.Clamp01(attackVolume * factor);
    }

    private void PlayAttackSound()
    {
        if (patrolSound != null)
        {
            patrolSound.Stop();
            patrolSound.volume = 0f;
        }
        if (attackSound == null || attackSound.clip == null) return;
        attackSound.volume = Mathf.Clamp01(attackVolume * SoundFactor());
        attackSound.Play();
    }

    private void LateUpdate()
    {
        if (animator == null || deathAudioPlayed) return;
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Dead"))
        {
            isDead = true;
            isChasing = false;
            isAttacking = false;
            StopAllCoroutines();
            attackRoutine = null;
            if (attackHitbox != null) attackHitbox.SetActive(false);
            Debug.Log("BAT: DA PHAT HIEN ANIMATION DEAD!", this);
            PlayDeathSound();
        }
    }

    public void PlayDeathSound()
    {
        if (deathAudioPlayed) return;
        if (patrolSound != null) patrolSound.Stop();
        if (attackSound != null) attackSound.Stop();
        if (deathSound == null || deathSound.clip == null)
        {
            Debug.LogError("BAT: THIEU AM THANH CHET!", this);
            return;
        }
        deathAudioPlayed = true;
        GameObject audioObject = new GameObject("BatDeathAudio");
        audioObject.transform.position = transform.position;
        AudioSource source = audioObject.AddComponent<AudioSource>();
        source.clip = deathSound.clip;
        source.volume = Mathf.Clamp01(deathVolume);
        source.spatialBlend = 0f;
        source.loop = false;
        source.playOnAwake = false;
        source.pitch = 1f;
        source.Play();
        Debug.Log("BAT: DA PHAT AM THANH CHET!", this);
        Destroy(audioObject, source.clip.length + 0.2f);
    }

    private void FixedUpdate()
    {
        if (isDead || isAttacking)
            return;

        if (player == null)
        {
            Patrol();
            return;
        }

        Vector2 playerPosition = PlayerBounds().center;

        // Khoang cach phat hien Player
        float distance = Vector2.Distance(
            rb.position,
            playerPosition
        );

        // Vi tri Bat can bay den
        Vector2 attackTarget = ChaseTarget();

        // Khoang cach den vi tri tan cong tren cao
        float distanceToAttack = Vector2.Distance(
            rb.position,
            attackTarget
        );

        // Debug moi giay
        if (showDebug && Time.time >= nextDebugTime)
        {
            nextDebugTime = Time.time + 1f;

            Debug.Log(
                $"BAT | Distance: {distance:F2}" +
                $" | AttackDistance: {distanceToAttack:F2}" +
                $" | Chasing: {isChasing}" +
                $" | LoseTimer: {lostPlayerTimer:F1}",
                this
            );
        }

        // PHAT HIEN PLAYER
        if (!isChasing)
        {
            if (distance <= detectionRange)
            {
                isChasing = true;
                lostPlayerTimer = 0f;

                if (showDebug)
                {
                    Debug.Log(
                        "BAT: DA PHAT HIEN PLAYER!",
                        this
                    );
                }
            }
        }
        // MAT DAU SAU MOT KHOANG THOI GIAN
        else
        {
            if (distance > loseRange)
            {
                lostPlayerTimer += Time.fixedDeltaTime;

                if (lostPlayerTimer >= loseDelay)
                {
                    isChasing = false;
                    lostPlayerTimer = 0f;

                    if (showDebug)
                    {
                        Debug.Log(
                            "BAT: MAT DAU PLAYER!",
                            this
                        );
                    }
                }
            }
            else
            {
                lostPlayerTimer = 0f;
            }
        }

        // DUOI THEO VA TAN CONG
        if (isChasing)
        {
            FacePlayer();
            if (distanceToAttack <= attackRange && Time.time >= nextAttackTime)
            {
                attackRoutine = StartCoroutine(Attack());
                return;
            }

            MoveTowards(
                attackTarget,
                chaseSpeed
            );
        }
        else
        {
            Patrol();
        }
    }

    private void Patrol()
    {
        float targetX = homePosition.x +
            Mathf.Sin(Time.time * patrolSpeed) *
            patrolRange;

        float targetY = homePosition.y +
            Mathf.Sin(Time.time * hoverSpeed) *
            hoverHeight;

        MoveTowards(
            new Vector2(targetX, targetY),
            patrolSpeed
        );
    }

    private void MoveTowards(Vector2 target, float speed)
    {
        Vector2 nextPosition = Vector2.MoveTowards(
            rb.position,
            target,
            speed * Time.fixedDeltaTime
        );

        // GIU KHOANG CACH VOI MAT DAT
        if (groundLayer.value != 0)
        {
            RaycastHit2D groundHit = Physics2D.Raycast(
                nextPosition,
                Vector2.down,
                minGroundClearance,
                groundLayer
            );

            if (groundHit.collider != null)
            {
                nextPosition.y +=
                    minGroundClearance - groundHit.distance;
            }
        }

        rb.MovePosition(nextPosition);

        if (!isChasing)
            FaceDirection(target.x - rb.position.x);
    }

    private void FaceDirection(float direction)
    {
        if (spriteRenderer != null && Mathf.Abs(direction) > 0.05f)
            spriteRenderer.flipX = direction < 0f;
    }

    private void FacePlayer()
    {
        if (player != null)
            FaceDirection(PlayerBounds().center.x - rb.position.x);
    }

    private IEnumerator Attack()
    {
        isAttacking = true;
        PlayAttackSound();

        // Lao xuong gan Player truoc khi phat animation can.
        float elapsed = 0f;
        while (player != null && elapsed < diveTimeout)
        {
            Vector2 biteTarget = BiteTarget();
            if ((rb.position.x - PlayerBounds().center.x) * attackSide < -0.1f)
            {
                nextAttackTime = Time.time + 0.25f;
                isAttacking = false;
                attackRoutine = null;
                yield break;
            }
            if (Vector2.Distance(rb.position, biteTarget) <= 0.12f)
                break;
            FacePlayer();
            MoveTowards(biteTarget, diveSpeed);
            yield return new WaitForFixedUpdate();
            elapsed += Time.fixedDeltaTime;
        }

        if (player == null)
        {
            isAttacking = false;
            attackRoutine = null;
            yield break;
        }
        if (Vector2.Distance(rb.position, BiteTarget()) > 0.35f)
        {
            nextAttackTime = Time.time + 0.25f;
            isAttacking = false;
            attackRoutine = null;
            yield break;
        }
        FacePlayer();

        if (showDebug)
        {
            Debug.Log(
                "BAT: BAT DAU ATTACK!",
                this
            );
        }

        // Phat animation Attack
        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }

        // Doi den luc gay sat thuong
        yield return new WaitForSeconds(
            Mathf.Max(0f, attackHitDelay)
        );

        // Bat AttackHitbox
        if (!isDead && attackHitbox != null)
        {
            attackHitbox.SetActive(true);

            if (showDebug)
            {
                Debug.Log(
                    "BAT: ATTACK HITBOX DA BAT!",
                    this
                );
            }
        }

        // Thoi gian Hitbox hoat dong
        yield return new WaitForSeconds(
            Mathf.Max(0.02f, hitboxDuration)
        );

        // Tat AttackHitbox
        if (attackHitbox != null)
        {
            attackHitbox.SetActive(false);

            if (showDebug)
            {
                Debug.Log(
                    "BAT: ATTACK HITBOX DA TAT!",
                    this
                );
            }
        }

        float remaining = Mathf.Max(
            0f,
            attackDuration -
            attackHitDelay -
            hitboxDuration
        );

        yield return new WaitForSeconds(remaining);

        nextAttackTime = Time.time + Mathf.Max(0f, attackCooldown);
        isAttacking = false;
        attackRoutine = null;
    }

    public void TakeDamage(int damage)
{
    if (isDead || damage <= 0)
        return;

    currentHealth -= damage;

    Debug.Log("BAT HP: " + currentHealth);

    if (currentHealth <= 0)
    {
        Die();
    }
    else if (animator != null)
    {
        animator.SetTrigger("Hurt");
    }
}

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log("BAT: DA GOI HAM DIE!");

        PlayDeathSound();

        Debug.Log("BAT: DA CHAY QUA PLAY DEATH SOUND!");

        isChasing = false;

        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
            attackRoutine = null;
        }

        if (attackHitbox != null)
        {
            attackHitbox.SetActive(false);
        }

        if (animator != null)
        {
            animator.ResetTrigger("Attack");
            animator.ResetTrigger("Hurt");
            animator.SetTrigger("Die");
        }

        if (showDebug)
        {
            Debug.Log("BAT DA CHET!", this);
        }

        Destroy(gameObject, deathDuration);
    }
    [ContextMenu("Test Death")]
private void TestDeath()
{
    if (Application.isPlaying)
    {
        Die();
    }
}

    private void OnDisable()
    {
        if (patrolSound != null) patrolSound.Stop();
        if (attackSound != null) attackSound.Stop();
        if (attackHitbox != null)
        {
            attackHitbox.SetActive(false);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 home = Application.isPlaying
            ? (Vector3)homePosition
            : transform.position;

        // Vung tuan tra
        Gizmos.color = Color.green;

        Gizmos.DrawWireCube(
            home,
            new Vector3(
                patrolRange * 2f,
                hoverHeight * 2f + 0.5f,
                0f
            )
        );

        // Vung phat hien
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );

        // Vung tan cong
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            attackRange
        );

        // Vi tri tan cong mong muon
        if (player != null)
        {
            Gizmos.color = Color.cyan;

            Vector3 attackTarget = new Vector3(
                player.position.x,
                player.position.y + chaseHeight,
                0f
            );

            Gizmos.DrawWireSphere(
                attackTarget,
                0.15f
            );
        }
    }
}
