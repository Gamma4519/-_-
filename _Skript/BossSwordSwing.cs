using UnityEngine;

public class BossSwordSwing : MonoBehaviour
{
    public int damage = 20;
    public float lifeTime = 0.5f;
    
    void Start()
    {
        Destroy(gameObject, lifeTime);
        DealDamage();
    }
    
    void DealDamage()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 0.8f);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                Health playerHealth = hit.GetComponent<Health>();
                if (playerHealth != null)
                    playerHealth.TakeDamage(damage);
            }
        }
    }
}