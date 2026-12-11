using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class QueenHealthBar : MonoBehaviour
{
    private Slider slider;
    private EclipseQueenHealth queen;

    private void Awake()
    {
        slider = GetComponent<Slider>();
        queen = GetComponentInParent<EclipseQueenHealth>();
    }

    private void LateUpdate()
    {
        if (queen == null)
            return;

        if (queen.CurrentHealth <= 0)
        {
            gameObject.SetActive(false);
            return;
        }

        Vector3 scale = transform.localScale;
        // Queen faces left by mirroring her hierarchy. Cancel that on the slider.
        scale.x = Mathf.Abs(scale.x) * Mathf.Sign(queen.transform.localScale.x);
        transform.localScale = scale;

        slider.normalizedValue = (float)queen.CurrentHealth / queen.MaxHealth;
    }
}
