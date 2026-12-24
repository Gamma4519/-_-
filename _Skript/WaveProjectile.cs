using UnityEngine;

public class WaveProjectile : MonoBehaviour
{
    public float speed = 4f;
    public float lifeTime = 2f;
    private Vector2 direction;
    
    public void Initialize(Vector2 dir)
    {
        direction = dir;
        Destroy(gameObject, lifeTime);
        
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }
    
    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            if (player != null)
            {
                player.ApplyDebuff();
                Debug.Log("🌀 Игрок поражён волной!");
            }
            Destroy(gameObject);
        }
        // Волна исчезает только при попадании в игрока
        // Сквозь стены пролетает
    }
}