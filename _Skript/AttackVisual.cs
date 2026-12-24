using UnityEngine;

public class AttackVisual : MonoBehaviour
{
    public int damage = 20;
    public float lifeTime = 0.3f;
    public LayerMask targetLayers;

    void Start()
    {
        Destroy(gameObject, lifeTime);
        Attack();
    }

    void Attack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 0.8f, targetLayers);

        foreach (Collider2D hit in hits)
        {
            // Ящики (не пробиваем)
            if (hit.CompareTag("Crate"))
            {
                InteractiveCrate crate = hit.GetComponent<InteractiveCrate>();
                if (crate != null && crate.isActive) continue;
            }

            // Обычный враг
            Health health = hit.GetComponent<Health>();
            if (health != null)
            {
                health.TakeDamage(damage);
                Debug.Log($"Атака нанесла {damage} урона {hit.name}");
            }

            // Босс
            BossKaishern boss = hit.GetComponent<BossKaishern>();
            if (boss != null)
            {
                boss.TakeDamage(damage);
                Debug.Log($"Атака нанесла {damage} урона боссу");
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.8f);
    }
}