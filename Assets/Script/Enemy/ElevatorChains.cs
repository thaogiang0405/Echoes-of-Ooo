
using UnityEngine;

public class ElevatorChains : MonoBehaviour
{
    [Header("Left Chain")]
    [SerializeField] private Transform anchorLeft;
    [SerializeField] private Transform attachLeft;
    [SerializeField] private SpriteRenderer chainLeft;

    [Header("Right Chain")]
    [SerializeField] private Transform anchorRight;
    [SerializeField] private Transform attachRight;
    [SerializeField] private SpriteRenderer chainRight;

    [Header("Settings")]
    [SerializeField] private float minLength = 0.05f;
    [SerializeField] private bool showDebug = false;

    private void Start()
    {
        if (anchorLeft == null || attachLeft == null ||
            chainLeft == null || anchorRight == null ||
            attachRight == null || chainRight == null)
        {
            Debug.LogError(
                "ELEVATOR: Chua gan du cac diem noi xich!",
                this
            );

            enabled = false;
            return;
        }

        SetupChain(chainLeft);
        SetupChain(chainRight);

        UpdateBothChains();
    }

    private void LateUpdate()
    {
        UpdateBothChains();
    }

    private void SetupChain(SpriteRenderer chain)
    {
        chain.drawMode = SpriteDrawMode.Tiled;

        // Dat Pivot o Center trong Sprite Import Settings
        chain.transform.localScale = Vector3.one;
        chain.transform.rotation = Quaternion.identity;
    }

    private void UpdateBothChains()
    {
        UpdateChain(anchorLeft, attachLeft, chainLeft);
        UpdateChain(anchorRight, attachRight, chainRight);
    }

    private void UpdateChain(
        Transform anchor,
        Transform attach,
        SpriteRenderer chain)
    {
        if (anchor == null || attach == null ||
            chain == null || chain.sprite == null)
            return;

        Vector3 top = anchor.position;
        Vector3 bottom = attach.position;

        // Vi tri giua hai diem
        Vector3 middle = (top + bottom) * 0.5f;

        // Dat xich thang dung tai vi tri giua
        chain.transform.position = middle;

        // Khoang cach theo phuong Y
        float worldLength = Mathf.Abs(top.y - bottom.y);

        // Quy doi ve kich thuoc local cua sprite
        float worldScaleY = Mathf.Abs(
            chain.transform.lossyScale.y
        );

        if (worldScaleY < 0.0001f)
            return;

        float localLength = worldLength / worldScaleY;

        // Giu nguyen chieu rong, chi thay doi chieu dai
        chain.size = new Vector2(
            chain.size.x,
            Mathf.Max(minLength, localLength)
        );

        if (showDebug)
        {
            Debug.DrawLine(
                top,
                bottom,
                Color.yellow
            );
        }
    }

    private void OnDrawGizmosSelected()
    {
        DrawConnection(anchorLeft, attachLeft);
        DrawConnection(anchorRight, attachRight);
    }

    private void DrawConnection(
        Transform anchor,
        Transform attach)
    {
        if (anchor == null || attach == null)
            return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(anchor.position, 0.07f);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(attach.position, 0.07f);

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(
            anchor.position,
            attach.position
        );
    }
}
