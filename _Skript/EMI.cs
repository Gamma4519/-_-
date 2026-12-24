using UnityEngine;

public class EMIPulse : MonoBehaviour
{
    [Header("Настройки")]
    public float stunDuration = 3f;
    public float lifeTime = 0.3f;
    
    void Start()
    {
        Debug.Log("🌀 EMIPulse создан!");
        Destroy(gameObject, lifeTime);
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Debug.Log($"🔍 EMIPulse коснулся: {other.gameObject.name}");
            
            // EnemyBrawler (ближний бой)
            EnemyBrawler brawler = other.GetComponent<EnemyBrawler>();
            if (brawler != null)
            {
                brawler.Stun(stunDuration);
                Debug.Log($"⚡ {other.gameObject.name} (Brawler) оглушен!");
            }
            
            // EnemySuicide (камикадзе)
            EnemySuicide suicide = other.GetComponent<EnemySuicide>();
            if (suicide != null)
            {
                suicide.Stun(stunDuration);
                Debug.Log($"⚡ {other.gameObject.name} (Suicide) оглушен!");
            }
            
            // EnemyScalpel (ассасин)
            EnemyScalpel scalpel = other.GetComponent<EnemyScalpel>();
            if (scalpel != null)
            {
                scalpel.Stun(stunDuration);
                Debug.Log($"⚡ {other.gameObject.name} (Scalpel) оглушен!");
            }
            
            // EnemyWhisperer (дебаффер)
            EnemyWhisperer whisperer = other.GetComponent<EnemyWhisperer>();
            if (whisperer != null)
            {
                whisperer.Stun(stunDuration);
                Debug.Log($"⚡ {other.gameObject.name} (Whisperer) оглушен!");
            }
        }
    }
}