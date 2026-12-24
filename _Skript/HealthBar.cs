using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Health playerHealth;
    public RectTransform healthBarFill;
    public float maxWidth = 300f;

    void Update()
    {
        if (playerHealth != null && healthBarFill != null)
        {
            float fillPercent = (float)playerHealth.currentHealth / playerHealth.maxHealth;
            healthBarFill.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, maxWidth * fillPercent);
        }
    }
}