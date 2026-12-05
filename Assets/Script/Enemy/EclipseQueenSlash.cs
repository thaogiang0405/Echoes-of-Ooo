using UnityEngine;

public class EclipseQueenSlash : MonoBehaviour
{
    [SerializeField] private BoxCollider2D slashHitbox;

    public void EnableSlashHitbox()
    {
        slashHitbox.enabled = true;
        Debug.Log("Slash: hitbox đã bật", slashHitbox);
    }

    public void DisableSlashHitbox()
    {
        slashHitbox.enabled = false;
    }
}