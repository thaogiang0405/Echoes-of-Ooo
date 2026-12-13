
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
    [SerializeField, Min(0f)] private float leftRange = 10f;
    [SerializeField, Min(0f)] private float rightRange = 5f;
    [SerializeField] private float patrolSpeed = 1.2f;
    [SerializeField] private float waitAtEdge = 0.5f;

    [Header("Chase")]
    [SerializeField] private float detectionRange = 8f;
    [SerializeField] private float chaseSpeed = 2.5f;
    [SerializeField] private float loseTargetTime = 1.5f;
    [SerializeField] private float hoverOffsetY = 1f;

    [Header("Attack")]
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private float minAttackDistance = 0.8f;
    [SerializeField] private float attackHeightRange = 1.5f;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private float attackDuration = 0.75f;
    [SerializeField] private float hitDelay = 0.375f;
    [SerializeField] private int attackDamage = 1;

    [Header("Attack Hitbox")]
    [SerializeField] private GameObject attackHitbox;
    [SerializeField] private float hitboxDuration = 0.15f;

    [Header("Health")]
    [SerializeField] private int maxHealth = 3;

    [Header("Facing")]
    [SerializeField] private bool faceRightByDefault = true;
    [SerializeField] private bool reverseAttackFacing = false;

    [Header("Audio")]
    [SerializeField] private AudioSource patrolSound;
    [SerializeField] private AudioSource chaseSound;
    [SerializeField] private AudioSource attackSound;
    [SerializeField] private AudioSource hurtSound;
    [SerializeField] private AudioSource deathSound;
    [SerializeField, Range(0f, 1f)] private float patrolVolume = 0.4f;
    [SerializeField, Range(0f, 1f)] private float chaseVolume = 0.5f;
    [SerializeField, Range(0f, 1f)] private float attackVolume = 0.6f;
    [SerializeField, Range(0f, 1f)] private float hurtVolume = 0.3f;
    [SerializeField, Range(0f, 1f)] private float deathVolume = 0.5f;
    [SerializeField] private float minSoundDistance = 5f;
    [SerializeField] private float maxSoundDistance = 20f;
    
    private bool deathAudioPlayed;

    private Rigidbody2D rb;
    private CircleCollider2D bodyCollider;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private Vector2 patrolCenter;
    private float LeftLimit => patrolCenter.x - Mathf.Max(0f, leftRange);
    private float RightLimit => patrolCenter.x + Mathf.Max(0f, rightRange);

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

    // ==============================
    // KHOI TAO
    // ==============================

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

        // Tim AttackHitbox
        if (attackHitbox == null)
        {
            Transform hitbox =
                transform.Find("AttackHitbox");

            if (hitbox != null)
                attackHitbox = hitbox.gameObject;
        }

        // Tat hitbox khi bat dau game
        if (attackHitbox != null)
        {
            attackHitbox.SetActive(false);
        }
        else
        {
            Debug.LogWarning(
                "GHOST: Khong tim thay AttackHitbox!",
                this
            );
        }

        currentHealth = Mathf.Max(1, maxHealth);
        ConfigureAudio(patrolSound, true);
        ConfigureAudio(chaseSound, true);
        ConfigureAudio(attackSound, false);
        ConfigureAudio(hurtSound, false);
        ConfigureAudio(deathSound, false);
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

    // ==============================
    // AI
    // ==============================

    private void ConfigureAudio(AudioSource source, bool loop)
    {
        if (source == null) return;
        source.Stop();
        source.playOnAwake = false;
        source.loop = loop;
        source.spatialBlend = 0f;
        source.volume = 0f;
    }

    private float SoundFactor()
    {
        if (player == null) return 0f;
        float min = Mathf.Max(0f, minSoundDistance);
        float max = Mathf.Max(min + 0.01f, maxSoundDistance);
        return 1f - Mathf.InverseLerp(min, max,
            Vector2.Distance(transform.position, player.position));
    }

    private void PlaySound(AudioSource source, float volume)
    {
        if (source == null || source.clip == null) return;
        source.volume = Mathf.Clamp01(volume * SoundFactor());
        if (source.volume > 0f) source.Play();
    }

    private void Update()
    {
        if (isDead) return;

        float factor = SoundFactor();

        UpdateLoopSound(patrolSound, patrolVolume * factor,
            !isChasing && !isAttacking);
        UpdateLoopSound(chaseSound, chaseVolume * factor,
            isChasing && !isAttacking);

        if (attackSound != null)
            attackSound.volume = Mathf.Clamp01(attackVolume * factor);
        if (hurtSound != null)
            hurtSound.volume = Mathf.Clamp01(hurtVolume * factor);
    }

    private void UpdateLoopSound(AudioSource source, float volume, bool shouldPlay)
    {
        if (source == null || source.clip == null ||
            !source.isActiveAndEnabled) return;

        float target = shouldPlay ? Mathf.Clamp01(volume) : 0f;
        source.volume = Mathf.MoveTowards(source.volume, target,
            2f * Time.deltaTime);

        if (target > 0f && !source.isPlaying)
            source.Play();
        else if (target <= 0f && source.volume <= 0.001f && source.isPlaying)
            source.Stop();
    }

    private void StopGhostAudio()
    {
        if (patrolSound != null) patrolSound.Stop();
        if (chaseSound != null) chaseSound.Stop();
        if (attackSound != null) attackSound.Stop();
        if (hurtSound != null) hurtSound.Stop();
        if (deathSound != null) deathSound.Stop();
    }

    private void PlayDeathSound()
    {
        if (deathAudioPlayed) return;
        deathAudioPlayed = true;
        StopGhostAudio();
        if (deathSound == null || deathSound.clip == null)
        {
            Debug.LogWarning("GHOST: Chua gan Death Sound!", this);
            return;
        }
        float volume = Mathf.Clamp01(deathVolume * SoundFactor());
        if (volume <= 0f) return;
        GameObject audioObject = new GameObject("GhostDeathAudio");
        audioObject.transform.position = transform.position;
        AudioSource source = audioObject.AddComponent<AudioSource>();
        source.clip = deathSound.clip;
        source.outputAudioMixerGroup = deathSound.outputAudioMixerGroup;
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;
        source.volume = volume;
        source.Play();
        Destroy(audioObject, source.clip.length + 0.2f);
        Debug.Log("GHOST: DA PHAT AM THANH CHET!", this);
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

        // Khong duoi Player qua xa pham vi hoat dong.
        if (playerPosition.x < LeftLimit - attackRange ||
            playerPosition.x > RightLimit + attackRange)
        {
            isChasing = false;
            loseTimer = 0f;
            Patrol();
            return;
        }

        // Phat hien Player
        if (distance <= detectionRange)
        {
            isChasing = true;

            loseTimer =
                Mathf.Max(0f, loseTargetTime);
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

        // Kiem tra khoang cach tan cong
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

        float targetX = patrolDirection > 0 ? RightLimit : LeftLimit;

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
        float standDistance = (minAttackDistance + attackRange) * 0.5f;
        float leftTarget = player.position.x - standDistance;
        float rightTarget = player.position.x + standDistance;

        // Chon phia co du cho dung chem trong pham vi.
        bool leftValid = leftTarget >= LeftLimit && leftTarget <= RightLimit;
        bool rightValid = rightTarget >= LeftLimit && rightTarget <= RightLimit;
        float targetX;

        if (leftValid && rightValid)
            targetX = facingDirection > 0 ? leftTarget : rightTarget;
        else if (leftValid)
            targetX = leftTarget;
        else if (rightValid)
            targetX = rightTarget;
        else if (player.position.x < LeftLimit)
            targetX = LeftLimit;
        else if (player.position.x > RightLimit)
            targetX = RightLimit;
        else
            targetX = player.position.x - LeftLimit >= RightLimit - player.position.x
                ? LeftLimit : RightLimit;

        Vector2 target = new Vector2(
            Mathf.Clamp(targetX, LeftLimit, RightLimit),
            player.position.y + hoverOffsetY
        );

        Vector2 next = Vector2.MoveTowards(rb.position, target,
            Mathf.Max(0f, chaseSpeed) * Time.fixedDeltaTime);
        next.x = Mathf.Clamp(next.x, LeftLimit, RightLimit);
        rb.MovePosition(next);

        if (Mathf.Abs(dx) > 0.05f)
            UpdateFacing(dx > 0f ? 1 : -1);

        SetMoving(Vector2.Distance(next, rb.position) > 0.001f);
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
                facingDirection =
                    dx > 0f ? 1 : -1;
            }
        }

        UpdateFacing(facingDirection);

        // Dam bao hitbox dang tat
        DisableAttackHitbox();

        // Chay animation Attack
        if (animator != null)
        {
            animator.ResetTrigger(AttackHash);

            if (animator.HasState(
                0,
                Animator.StringToHash(
                    "Base Layer.Ghost_Attack"
                )))
            {
                animator.Play(
                    "Ghost_Attack",
                    0,
                    0f
                );
            }
            else
            {
                animator.SetTrigger(AttackHash);
            }

            animator.Update(0f);
        }

        Debug.Log("GHOST: Dang chem Player!");

        float duration =
            Mathf.Max(0.01f, attackDuration);

        float delay = Mathf.Clamp(
            hitDelay,
            0f,
            duration
        );

        // Doi den frame chem
        yield return new WaitForSeconds(delay);

        if (!isDead) PlaySound(attackSound, attackVolume);

        float activeTime = Mathf.Clamp(
            hitboxDuration,
            0f,
            duration - delay
        );

        // Bat hitbox de Player nhan sat thuong
        if (!isDead && activeTime > 0f)
        {
            EnableAttackHitbox();
        }

        // Giu hitbox trong thoi gian ngan
        yield return new WaitForSeconds(activeTime);

        // Tat hitbox sau khi chem
        DisableAttackHitbox();

        // Doi animation tan cong ket thuc
        yield return new WaitForSeconds(
            Mathf.Max(
                0f,
                duration - delay - activeTime
            )
        );

        // Doi animation Attack chay het
        if (animator != null)
        {
            while (!isDead)
            {
                AnimatorStateInfo state =
                    animator.GetCurrentAnimatorStateInfo(0);

                if (!state.IsName("Ghost_Attack") ||
                    state.normalizedTime >= 1f)
                {
                    break;
                }

                yield return null;
            }
        }

        if (isDead)
            yield break;

        isAttacking = false;

        UpdateFacing(facingDirection);

        nextAttackTime = Time.time +
            Mathf.Max(0f, attackCooldown);
    }

    // ==============================
    // BAT VA TAT ATTACK HITBOX
    // ==============================

    

private void EnableAttackHitbox()
{
    if (attackHitbox == null || isDead || player == null)
        return;

    // Xac dinh huong Player
    int direction = player.position.x >= rb.position.x
        ? 1 : -1;

    UpdateFacing(direction);

    // Dat Hitbox ve phia Player theo toa do the gioi
    Vector3 pos = attackHitbox.transform.position;

    pos.x = rb.position.x + direction * 0.9f;
    pos.y = rb.position.y;

    attackHitbox.transform.position = pos;

    // Loai bo do lech cua Collider
    Collider2D col = attackHitbox.GetComponent<Collider2D>();

    if (col != null)
        col.offset = Vector2.zero;

    attackHitbox.SetActive(true);

    Debug.Log("GHOST: Hitbox direction = " + direction);
}



    private void DisableAttackHitbox()
    {
        if (attackHitbox == null)
            return;

        attackHitbox.SetActive(false);
    }

    private void OnDisable()
    {
        StopGhostAudio();
        DisableAttackHitbox();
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
        else
        {
            PlaySound(hurtSound, hurtVolume);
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
    PlayDeathSound();

    StopAllCoroutines();

    DisableAttackHitbox();

    if (bodyCollider != null)
        bodyCollider.enabled = false;

    if (animator != null)
    {
        animator.ResetTrigger(AttackHash);
        animator.ResetTrigger(DieHash);
        animator.SetBool(IsMovingHash, false);

        animator.speed = 1f;

        animator.Play(
            "Base Layer.Ghost_Death",
            0,
            0f
        );

        animator.Update(0f);
    }

    Debug.Log("GHOST: Da chet!");

    StartCoroutine(DestroyAfterDeath());
}
private IEnumerator DestroyAfterDeath()
{
    yield return null;

    if (animator != null)
    {
        while (true)
        {
            AnimatorStateInfo state =
                animator.GetCurrentAnimatorStateInfo(0);

            if (state.IsName("Base Layer.Ghost_Death") &&
                state.normalizedTime >= 1f)
            {
                break;
            }

            yield return null;
        }
    }

    Destroy(gameObject);
}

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

        // Duong tuan tra
        Gizmos.color = Color.cyan;

        Vector3 left = center +
            Vector3.left * Mathf.Max(0f, leftRange);

        Vector3 right = center +
            Vector3.right * Mathf.Max(0f, rightRange);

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
