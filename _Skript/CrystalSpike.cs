using UnityEngine;

public class CrystalSpike : MonoBehaviour
{
    [Header("Настройки урона")]
    public int damage = 15; // Сколько урона наносит шип

    void Start()
    {
        Destroy(gameObject, 0.6f); // Сам уничтожится через 0.6 сек[cite: 6]
    }

    // Этот метод сработает автоматически, когда триггер-коллайдер шипа пересечётся с игроком
    void OnTriggerEnter2D(Collider2D other)
    {
        // Проверяем, что объект, в который мы врезались — это игрок
        if (other.CompareTag("Player"))
        {
            // Пытаемся взять компонент Health у игрока
            Health playerHealth = other.GetComponent<Health>();
            
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
                
                // Опционально: если шип должен исчезать СРАЗУ после того, как уколол игрока,
                // раскомментируй строчку ниже:
                // Destroy(gameObject);
            }
        }
    }
}