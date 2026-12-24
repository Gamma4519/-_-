using UnityEngine;
using System.Collections;

public class EnemySuicide : MonoBehaviour
{
    [Header("Settings")]
    public float detectionRange = 5f;
    public float chaseSpeed = 3f;
    public float explosionRadius = 2f;
    public int explosionDamage = 40;
    public float explosionDelay = 0.5f;
    public GameObject explosionEffect;
    
    private Transform player;
    private bool isExploding = false;
    private bool isStunned = false;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private Vector3 originalScale;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        originalScale = transform.localScale;
    }

    void Update()
    {
        if (player == null || isExploding || isStunned) return;
        
        float distance = Vector2.Distance(transform.position, player.position);
        if (distance <= detectionRange)
        {
            ChasePlayer();
            if (distance <= explosionRadius)
                StartCoroutine(Explode());
        }
        else
        {
            StopChasing();
        }
    }

    void ChasePlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * chaseSpeed;
        
        if (direction.x != 0)
        {
            float newScaleX = Mathf.Sign(direction.x) * Mathf.Abs(originalScale.x);
            transform.localScale = new Vector3(newScaleX, originalScale.y, originalScale.z);
        }
    }

    void StopChasing()
    {
        rb.linearVelocity = Vector2.zero;
    }

    IEnumerator Explode()
    {
        if (isExploding) yield break;
        isExploding = true;
        rb.linearVelocity = Vector2.zero;
        
        for (int i = 0; i < 3; i++)
        {
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(0.1f);
        }
        
        if (explosionEffect != null)
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        foreach (Collider2D hit in hitColliders)
        {
            if (hit.CompareTag("Player"))
            {
                Health playerHealth = hit.GetComponent<Health>();
                if (playerHealth != null)
                    playerHealth.TakeDamage(explosionDamage);
            }
        }
        Destroy(gameObject);
    }

    public void Stun(float duration)
    {
        if (!isStunned && !isExploding)
            StartCoroutine(StunRoutine(duration));
    }

    IEnumerator StunRoutine(float duration)
    {
        isStunned = true;
        rb.linearVelocity = Vector2.zero;
        spriteRenderer.color = Color.cyan;
        yield return new WaitForSeconds(duration);
        spriteRenderer.color = Color.white;
        isStunned = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}