using UnityEngine;
using UnityEngine.UI;

public class FloatingHealthUI : MonoBehaviour
{
    public Text healthText;
    public Health playerHealth;  // ← перетащи игрока сюда вручную

    void Update()
    {
        if (playerHealth != null && healthText != null)
        {
            healthText.text = $"{playerHealth.currentHealth} / {playerHealth.maxHealth}";
        }
    }
}