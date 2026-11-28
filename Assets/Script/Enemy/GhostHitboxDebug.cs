
using UnityEngine;

public class GhostHitboxDebug : MonoBehaviour
{
    [Header("Damage")]
    [SerializeField] private bool takeDamageOnHit = true;
    [SerializeField] private int damage = 1;

    private GhostReaperAI ghostAI;

    private void Awake()
    {
        ghostAI = GetComponentInParent<GhostReaperAI>();

        if (ghostAI == null)
        {
            Debug.LogError(
                "GHOST: Khong tim thay GhostReaperAI!",
                this
            );
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log(
            "GHOST HIT: " + other.name +
            " | TAG: " + other.tag,
            this
        );

        if (!other.CompareTag("PlayerSword"))
            return;

        Debug.Log(
            "GHOST: Bi kiem Player chem trung!",
            this
        );

        if (!takeDamageOnHit)
        {
            Debug.LogWarning(
                "GHOST: Take Damage On Hit dang tat!",
                this
            );
            return;
        }

        if (ghostAI == null)
            return;

        ghostAI.TakeDamage(Mathf.Max(1, damage));
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        // Khong tru mau lien tuc.
    }
}
