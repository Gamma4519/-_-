using UnityEngine;
using System.Collections;

public class EnemyBrawler : MonoBehaviour
{
    [Header("Patrol")]
    public Transform[] patrolPoints;
    public float patrolSpeed = 2f;
    
    [Header("Combat")]
    public float detectionRange = 5f;
    public float attackRange = 1.5f;
    public int damage = 10;
    public float attackCooldown = 1f;
    
    private int currentPoint;
    private Transform player; // Ссылка на игрока
    private float nextAttackTime;
    private bool isStunned = false;
    private SpriteRenderer spriteRenderer;
    private float originalSpeed;
    private Vector3 originalScale; // сохранённый масштаб

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalSpeed = patrolSpeed;
        originalScale = transform.localScale; // запоминаем масштаб
        
        // КОСТЫЛЬ: Если ссылку никто не передал при спавне, берём её напрямую из CheckpointManager
        if (player == null && CheckpointManager.Instance != null)
        {
            player = CheckpointManager.Instance.player;
        }

        // На всякий случай: если CheckpointManager ещё не проснулся, ищем по тегу
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
        }
        
        if (patrolPoints != null && patrolPoints.Length > 0)
            transform.position = patrolPoints[0].position;
    }

    // Этот метод твой Босс может вызывать сразу после Instantiate, чтобы передать игрока вручную!
    public void SetPlayer(Transform playerTransform)
    {
        player = playerTransform;
    }

    void Update()
    {
        if (isStunned || player == null) return;
        
        float distToPlayer = Vector2.Distance(transform.position, player.position);
        
        if (distToPlayer <= detectionRange)
        {
            Chase();
            if (distToPlayer <= attackRange && Time.time >= nextAttackTime)
            {
                Attack();
                nextAttackTime = Time.time + attackCooldown;
            }
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;
        
        Transform target = patrolPoints[currentPoint];
        transform.position = Vector2.MoveTowards(transform.position, target.position, patrolSpeed * Time.deltaTime);
        
        if (Vector2.Distance(transform.position, target.position) < 0.1f)
            currentPoint = (currentPoint + 1) % patrolPoints.Length;
        
        UpdateFacing(target.position.x);
    }

    void Chase()
    {
        Vector2 targetPos = new Vector2(player.position.x, transform.position.y);
        transform.position = Vector2.MoveTowards(transform.position, targetPos, patrolSpeed * 1.5f * Time.deltaTime);
        UpdateFacing(player.position.x);
    }

    void Attack()
    {
        if (player != null && Vector2.Distance(transform.position, player.position) <= attackRange)
        {
            Health playerHealth = player.GetComponent<Health>();
            if (playerHealth != null)
                playerHealth.TakeDamage(damage);
        }
    }

    void UpdateFacing(float targetX)
    {
        if (targetX > transform.position.x)
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        else if (targetX < transform.position.x)
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
    }

    public void Stun(float duration)
    {
        if (!isStunned)
            StartCoroutine(StunRoutine(duration));
    }

    IEnumerator StunRoutine(float duration)
    {
        isStunned = true;
        spriteRenderer.color = Color.cyan;
        patrolSpeed = 0;
        
        yield return new WaitForSeconds(duration);
        
        spriteRenderer.color = Color.white;
        patrolSpeed = originalSpeed;
        isStunned = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}