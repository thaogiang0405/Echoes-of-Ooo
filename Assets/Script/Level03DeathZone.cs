using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(BoxCollider2D))]
public class Level03DeathZone : MonoBehaviour
{
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private Image healthFill;
    [SerializeField] private GameObject menuBoard;

    private static readonly int Die = Animator.StringToHash("Die");
    private BoxCollider2D spikeZone;
    private bool triggered;

    private void Awake()
    {
        spikeZone = GetComponent<BoxCollider2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Rigidbody2D body = other.attachedRigidbody;
        if (triggered || !other.CompareTag("Player") || body == null)
            return;

        triggered = true;
        Variables.Application.Set("PlayerHealth", 0);
        healthFill.fillAmount = 0f;

        body.linearVelocity = Vector2.zero;
        // The last death sprite has its pivot at the bottom.
        body.position = new Vector2(body.position.x, spikeZone.bounds.max.y);
        body.simulated = false;
        playerAnimator.SetTrigger(Die);

        StartCoroutine(ShowGameOver());
    }

    private IEnumerator ShowGameOver()
    {
        yield return new WaitForSecondsRealtime(1f);
        menuBoard.SetActive(true);
    }
}
