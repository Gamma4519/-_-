using UnityEngine;
using System.Collections;

public class EnemyWhisperer : MonoBehaviour
{
    [Header("Настройки")]
    public float agroRange = 8f;
    public float attackRange = 5f;
    public float moveSpeed = 2f;
    public float attackWindupTime = 1.5f;
    public float attackCooldown = 5f;
    public GameObject wavePrefab;
    
    [Header("Индикатор")]
    public SpriteRenderer[] indicatorLights;
    public Color[] indicatorColors = { Color.red, Color.yellow, Color.green };
    
    private Transform player;
    private bool isAttacking = false;
    private bool isChasing = false;
    private float nextAttackTime;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private Color originalColor;
    private bool isStunned = false;
    private float originalGravityScale;
    private Vector2 direction;
    
    // СОХРАНЯЕМ ОРИГИНАЛЬНЫЙ МАСШТАБ
    private Vector3 originalScale;
    
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        originalColor = spriteRenderer.color;
        
        // Сохраняем оригинальный масштаб
        originalScale = transform.localScale;
        
        if (rb != null)
        {
            originalGravityScale = rb.gravityScale;
        }
        
        if (indicatorLights != null)
        {
            foreach (var light in indicatorLights)
            {
                if (light != null) light.enabled = false;
            }
        }
    }
    
    void Update()
    {
        if (player == null || isAttacking || isStunned) return;
        
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        
        if (distanceToPlayer <= attackRange && Time.time >= nextAttackTime && !isAttacking)
        {
            StartCoroutine(AttackRoutine());
            nextAttackTime = Time.time + attackCooldown;
        }
        else if (distanceToPlayer <= agroRange && distanceToPlayer > attackRange)
        {
            ChasePlayer();
        }
        else
        {
            StopChasing();
        }
    }
    
    void ChasePlayer()
    {
        if (isChasing) return;
        isChasing = true;
        
        if (rb != null)
        {
            direction = (player.position - transform.position).normalized;
            rb.linearVelocity = new Vector2(direction.x * moveSpeed, 0);
        }
        
        // ПОВОРОТ С СОХРАНЕНИЕМ МАСШТАБА
        if (direction.x != 0)
        {
            float targetScaleX = Mathf.Sign(direction.x) * Mathf.Abs(originalScale.x);
            transform.localScale = new Vector3(targetScaleX, originalScale.y, originalScale.z);
        }
    }
    
    void StopChasing()
    {
        if (!isChasing) return;
        isChasing = false;
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }
    
    IEnumerator AttackRoutine()
    {
        isAttacking = true;
        StopChasing();
        if (rb != null) rb.linearVelocity = Vector2.zero;
        
        for (int i = 0; i < indicatorColors.Length; i++)
        {
            if (i < indicatorLights.Length && indicatorLights[i] != null)
            {
                indicatorLights[i].color = indicatorColors[i];
                indicatorLights[i].enabled = true;
            }
            yield return new WaitForSeconds(attackWindupTime / indicatorColors.Length);
        }
        
        if (player != null && wavePrefab != null)
        {
            Vector2 waveDirection = (player.position - transform.position).normalized;
            GameObject wave = Instantiate(wavePrefab, transform.position, Quaternion.identity);
            WaveProjectile waveScript = wave.GetComponent<WaveProjectile>();
            if (waveScript != null)
            {
                waveScript.Initialize(waveDirection);
            }
        }
        
        Debug.Log("🌊 Шепот выпустил волну!");
        
        yield return new WaitForSeconds(0.5f);
        
        foreach (var light in indicatorLights)
        {
            if (light != null) light.enabled = false;
        }
        
        isAttacking = false;
    }
    
    public void Stun(float duration)
    {
        if (!isStunned)
            StartCoroutine(StunRoutine(duration));
    }
    
    IEnumerator StunRoutine(float duration)
    {
        if (isAttacking)
        {
            StopAllCoroutines();
            foreach (var light in indicatorLights)
            {
                if (light != null) light.enabled = false;
            }
            isAttacking = false;
        }
        
        StopChasing();
        
        isStunned = true;
        
        if (rb != null)
        {
            rb.gravityScale = 0;
            rb.linearVelocity = Vector2.zero;
        }
        
        spriteRenderer.color = Color.cyan;
        Debug.Log($"💙 Шепот оглушен на {duration} секунд!");
        
        yield return new WaitForSeconds(duration);
        
        if (rb != null)
        {
            rb.gravityScale = originalGravityScale;
        }
        
        spriteRenderer.color = originalColor;
        isStunned = false;
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, agroRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}