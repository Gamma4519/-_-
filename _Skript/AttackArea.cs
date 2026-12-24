using UnityEngine;

public class AttackArea : MonoBehaviour
{
    private int damage;

    public void SetDamage(int newDamage)
    {
        damage = newDamage;
        Debug.Log("🎯 AttackArea получил урон: " + damage);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("🔍 AttackArea столкнулся с: " + other.gameObject.name);
        
        // Проверка на обычного врага
        if (other.CompareTag("Enemy"))
        {
            Health enemyHealth = other.GetComponent<Health>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
                Debug.Log("🎯 Это ВРАГ! Наношу урон: " + damage);
            }
        }
        
        // Проверка на босса (отдельно, так как у него нет компонента Health)
        if (other.CompareTag("Boss"))
        {
            BossKaishern boss = other.GetComponent<BossKaishern>();
            if (boss != null)
            {
                boss.TakeDamage(damage);
                Debug.Log("👑 Это БОСС! Наношу урон: " + damage);
            }
        }
    }
}