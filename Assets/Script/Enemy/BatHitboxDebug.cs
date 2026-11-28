
using UnityEngine;

public class BatHitboxDebug : MonoBehaviour
{
    private void OnEnable()
    {
        Debug.Log("BAT: Hitbox da duoc bat!");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log(
            "BAT HIT: " + other.gameObject.name +
            " | TAG: " + other.tag
        );
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        // Chi dung de kiem tra khi can.
        // Khong tru mau o day.
    }
}
