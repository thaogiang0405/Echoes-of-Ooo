
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class FireTrap : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject fireEffect;
    [SerializeField] private Animator fireAnimator;

    [Header("Timing")]
    [SerializeField] private float idleTime = 2f;
    [SerializeField] private float startTime = 0.3f;
    [SerializeField] private float burnTime = 1.5f;
    [SerializeField] private float endTime = 0.5f;

    [Header("Damage")]
    [SerializeField] private int damage = 1;
    [SerializeField] private float damageInterval = 0.5f;

    private BoxCollider2D fireCollider;
    private Rigidbody2D rb;

    private bool isBurning;
    private float nextDamageTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        fireCollider = GetComponent<BoxCollider2D>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        fireCollider.isTrigger = true;
        fireCollider.enabled = false;

        // Tu dong tim FireEffect
        if (fireEffect == null)
        {
            Transform effect = transform.Find("FireEffect");

            if (effect != null)
                fireEffect = effect.gameObject;
        }

        // Tu dong tim Animator
        if (fireAnimator == null && fireEffect != null)
        {
            fireAnimator =
                fireEffect.GetComponent<Animator>();
        }

        if (fireEffect == null || fireAnimator == null)
        {
            Debug.LogError(
                "FIRE TRAP: Thieu FireEffect hoac Animator!",
                this
            );

            enabled = false;
            return;
        }

        fireEffect.SetActive(false);
    }

    private void OnEnable()
    {
        if (fireEffect == null || fireAnimator == null)
            return;

        StartCoroutine(FireCycle());
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        isBurning = false;

        if (fireCollider != null)
            fireCollider.enabled = false;

        if (fireEffect != null)
            fireEffect.SetActive(false);
    }

    private IEnumerator FireCycle()
    {
        while (true)
        {
            // ========================
            // 1. TAT LUA - AN TOAN
            // ========================

            isBurning = false;
            fireCollider.enabled = false;
            fireEffect.SetActive(false);

            yield return new WaitForSeconds(
                Mathf.Max(0.01f, idleTime)
            );

            // ========================
            // 2. LUA BAT DAU XUAT HIEN
            // ========================

            fireEffect.SetActive(true);

            fireAnimator.Play("Fire_Start", 0, 0f);

            yield return new WaitForSeconds(
                Mathf.Max(0.01f, startTime)
            );

            // ========================
            // 3. PHUN LUA - GAY DAMAGE
            // ========================

            fireAnimator.Play("Fire_Burn", 0, 0f);

            isBurning = true;
            fireCollider.enabled = true;

            nextDamageTime = Time.time;

            yield return new WaitForSeconds(
                Mathf.Max(0.01f, burnTime)
            );

            // ========================
            // 4. LUA TAT DAN
            // ========================

            isBurning = false;
            fireCollider.enabled = false;

            fireAnimator.Play("Fire_End", 0, 0f);

            yield return new WaitForSeconds(
                Mathf.Max(0.01f, endTime)
            );
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        DamagePlayer(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        DamagePlayer(other);
    }

    private void DamagePlayer(Collider2D other)
    {
        if (!isBurning)
            return;

        GameObject target;

        if (other.attachedRigidbody != null)
        {
            target =
                other.attachedRigidbody.gameObject;
        }
        else
        {
            target = other.gameObject;
        }

        // Chi gay sat thuong cho Player
        if (!target.CompareTag("Player"))
            return;

        // Khong gay sat thuong lien tuc moi frame
        if (Time.time < nextDamageTime)
            return;

        target.SendMessage(
            "TakeDamage",
            damage,
            SendMessageOptions.DontRequireReceiver
        );

        nextDamageTime = Time.time +
            Mathf.Max(0.01f, damageInterval);

        Debug.Log("FIRE TRAP: Player bi trung lua!");
    }
}
