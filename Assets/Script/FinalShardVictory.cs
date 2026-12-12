using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class FinalShardVictory : MonoBehaviour
{
    [SerializeField] private Animator queen;
    [SerializeField, Min(1)] private int requiredDragons = 3;
    [SerializeField] private GameObject winBoard;

    private static readonly int IsDead = Animator.StringToHash("IsDead");
    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || winBoard == null || !IsPlayer(other))
            return;

        if (queen == null || !queen.GetBool(IsDead))
            return;

        int defeatedDragons = 0;
        foreach (DragonBossHealth dragon in FindObjectsByType<DragonBossHealth>(
                     FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (dragon.gameObject.scene != gameObject.scene)
                continue;

            if (!dragon.TryGetComponent(out Animator dragonAnimator) ||
                !dragonAnimator.GetBool(IsDead))
                return;

            defeatedDragons++;
        }

        if (defeatedDragons < requiredDragons)
            return;

        collected = true;
        winBoard.SetActive(true);
        Unity.VisualScripting.CustomEvent.Trigger(
            winBoard.transform.parent.gameObject, "UpdateWinBoard");
        gameObject.SetActive(false);
        gameObject.SetActive(false);
    }

    private static bool IsPlayer(Collider2D other)
    {
        return other.CompareTag("Player") ||
            (other.attachedRigidbody != null && other.attachedRigidbody.CompareTag("Player"));
    }
}
