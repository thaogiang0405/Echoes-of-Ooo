using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class DragonHealthBar : MonoBehaviour
{
    private Slider slider;
    private DragonBossHealth dragon;

    private void Awake()
    {
        slider = GetComponent<Slider>();
        dragon = GetComponentInParent<DragonBossHealth>();
    }

    private void LateUpdate()
    {
        if (dragon == null)
            return;

        if (dragon.CurrentHealth <= 0)
        {
            gameObject.SetActive(false);
            return;
        }

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * Mathf.Sign(dragon.transform.localScale.x);
        transform.localScale = scale;

        slider.normalizedValue = (float)dragon.CurrentHealth / dragon.MaxHealth;
    }
}
