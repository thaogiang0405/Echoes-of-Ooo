
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SmoothChainStretch : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform topPoint;
    [SerializeField] private Transform bottomPoint;

    [Header("Settings")]
    [SerializeField] private float minHeight = 0.05f;

    private SpriteRenderer chainRenderer;
    private float fixedWidth;

    private void Awake()
    {
        chainRenderer = GetComponent<SpriteRenderer>();

        // Luu chieu rong ban dau
        fixedWidth = chainRenderer.size.x;
    }

    private void LateUpdate()
    {
        if (topPoint == null || bottomPoint == null)
            return;

        Vector3 top = topPoint.position;
        Vector3 bottom = bottomPoint.position;

        // Do dai xich theo World Space
        float worldHeight = Mathf.Abs(top.y - bottom.y);

        // Tinh Scale thuc te cua xich
        float scaleY = Mathf.Abs(transform.lossyScale.y);

        if (scaleY < 0.0001f)
            return;

        float localHeight = worldHeight / scaleY;

        // Chi thay doi Position Y
        // KHONG thay doi Position X
        Vector3 pos = transform.position;

        pos.y = (top.y + bottom.y) * 0.5f;

        transform.position = pos;

        // Chi thay doi Height
        // Giu nguyen Width
        chainRenderer.drawMode = SpriteDrawMode.Tiled;

        chainRenderer.size = new Vector2(
            fixedWidth,
            Mathf.Max(minHeight, localHeight)
        );
    }
}
