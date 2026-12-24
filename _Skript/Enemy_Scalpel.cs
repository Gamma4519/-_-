using UnityEngine;
using System.Collections;

public class EnemyScalpel : MonoBehaviour
{
    [Header("Settings")]
    public float detectionRange = 4f;
    public float jumpForce = 15f;
    public int jumpDamage = 25;
    public float groundCombatSpeed = 3f;
    public int groundDamage = 10;
    public float groundAttackCooldown = 1f;
    
    private Transform player;
    private bool isStunned = false;
    private bool isOnCeiling = true;
    private bool isJumping = false;
    private float nextGroundAttack;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector3 ceilingPosition;
    private Color originalColor;
    private Vector3 originalScale;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
        originalScale = transform.localScale;
        
        ceilingPosition = transform.position;
        rb.gravityScale = 0;
        UpdateSpriteOrientation();
    }

    void Update()
    {
        if (player == null || isStunned) return;
        
        if (isOnCeiling)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, player.position);
            if (distanceToPlayer <= detectionRange && !isJumping)
                StartCoroutine(JumpAttack());
        }
        else
        {
            ChaseAndAttack();
        }
    }

    IEnumerator JumpAttack()
    {
        isJumping = true;
        for (int i = 0; i < 3; i++)
        {
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.15f);
            spriteRenderer.color = originalColor;
            yield return new WaitForSeconds(0.15f);
        }
        
        rb.gravityScale = 3;
        Vector2 jumpDirection = (player.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(jumpDirection.x * jumpForce * 0.5f, jumpForce);
        
        yield return new WaitForSeconds(0.5f);
        float landTime = Time.time;
        while (rb.linearVelocity.y < -0.1f && Time.time - landTime < 1f) yield return null;
        
        if (Vector2.Distance(transform.position, player.position) < 1.5f)
        {
            Health playerHealth = player.GetComponent<Health>();
            if (playerHealth != null) playerHealth.TakeDamage(jumpDamage);
        }
        
        isOnCeiling = false;
        isJumping = false;
        UpdateSpriteOrientation();
        
        isStunned = true;
        spriteRenderer.color = Color.gray;
        yield return new WaitForSeconds(1.5f);
        spriteRenderer.color = originalColor;
        isStunned = false;
    }

    void ChaseAndAttack()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * groundCombatSpeed, rb.linearVelocity.y);
        
        if (direction.x != 0)
        {
            float newScaleX = Mathf.Sign(direction.x) * Mathf.Abs(originalScale.x);
            transform.localScale = new Vector3(newScaleX, originalScale.y, originalScale.z);
        }
        
        if (Time.time >= nextGroundAttack && Vector2.Distance(transform.position, player.position) < 1.2f)
        {
            Attack();
            nextGroundAttack = Time.time + groundAttackCooldown;
        }
    }

    void Attack()
    {
        Health playerHealth = player.GetComponent<Health>();
        if (playerHealth != null) playerHealth.TakeDamage(groundDamage);
    }

    void UpdateSpriteOrientation()
    {
        if (isOnCeiling)
            transform.localScale = new Vector3(originalScale.x, -Mathf.Abs(originalScale.y), originalScale.z);
        else
            transform.localScale = originalScale;
    }

    public void Stun(float duration)
    {
        if (!isStunned)
            StartCoroutine(StunRoutine(duration));
    }

    IEnumerator StunRoutine(float duration)
    {
        isStunned = true;
        if (isJumping) { StopAllCoroutines(); isJumping = false; }
        rb.linearVelocity = Vector2.zero;
        spriteRenderer.color = Color.cyan;
        yield return new WaitForSeconds(duration);
        spriteRenderer.color = originalColor;
        isStunned = false;
    }

    public void ReturnToCeiling()
    {
        if (!isOnCeiling)
            StartCoroutine(ReturnToCeilingRoutine());
    }

    IEnumerator ReturnToCeilingRoutine()
    {
        isStunned = true;
        transform.position = ceilingPosition;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0;
        isOnCeiling = true;
        UpdateSpriteOrientation();
        yield return new WaitForSeconds(1f);
        isStunned = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 1.2f);
    }
}