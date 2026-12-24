using UnityEngine;
using System.Collections;

public class BossKaishern : MonoBehaviour
{
    // ===== ОСНОВНОЕ =====
    public int maxHealth = 300;
    private int currentHealth;
    public float moveSpeed = 2f;
    public float phase2Threshold = 0.5f;
    public float phase3Threshold = 0.2f;

    // ===== АКТИВАЦИЯ =====
    public float activationRange = 5f;
    private bool isActivated = false;

    // ===== AI =====
    public float safeDistance = 3.5f;
    private bool isRetreating = false;
    private float globalAttackCooldown = 1.5f;
    private float nextAttackReadyTime;

    // ===== РАЗМЕР =====
    public Vector3 bossScale = new Vector3(3f, 3f, 1f);
    private Vector3 originalScale;

    // ===== СПРАЙТЫ =====
    public Sprite phase1Sprite;
    public Sprite phase2Sprite;
    public Sprite phase3Sprite;
    private SpriteRenderer sr;

    // ===== ПРЕФАБЫ =====
    public GameObject shockwavePrefab;
    public GameObject crystalSpikePrefab;
    public GameObject executionMarkerPrefab;
    public GameObject crystalPrefab;
    public GameObject summonEnemyPrefab;

    // ===== ФАЗА 1 =====
    public float slamDamage = 15f;
    public float slamCooldown = 6f;
    public int slamWaveCount = 3;
    public float slamWaveDelay = 0.2f;

    public float barrageDamage = 18f;
    public float barrageCooldown = 5f;
    public int barrageCount = 5;
    public float barrageSpacing = 1.2f;
    public float barrageDelay = 0.6f;
    public float summonCooldown = 8f;

    // ===== ФАЗА 2 =====
    public float stormDamage = 12f;
    public float stormCooldown = 8f;
    public int stormCrystalCount = 6;

    public float executionDamage = 35f;
    public float executionCooldown = 6f;

    // ===== ВРЕМЕНА =====
    private float nextSlamTime;
    private float nextBarrageTime;
    private float nextSummonTime;
    private float nextStormTime;
    private float nextExecutionTime;

    // ===== СИСТЕМНЫЕ =====
    private Transform player;
    private Rigidbody2D rb;
    private bool isPhase2 = false;
    private bool isPhase3 = false;
    private bool isAttacking = false;
    private bool isDead = false;
    private bool isMovementLocked = false;

    void Start()
    {
        GameObject playerGO = GameObject.FindGameObjectWithTag("Player");
        if (playerGO != null) player = playerGO.transform;

        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        originalScale = bossScale;
        transform.localScale = originalScale;
        currentHealth = maxHealth;
        if (sr != null && phase1Sprite != null) sr.sprite = phase1Sprite;

        Debug.Log($"Босс появился. HP: {currentHealth}/{maxHealth}");
    }

    public void SetMovementLock(bool lockMovement)
    {
        isMovementLocked = lockMovement;
        if (lockMovement && rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    // Initializes boss combat values from the enemy database.
    public void ApplyDatabaseStats(int databaseMaxHealth, float databaseMoveSpeed)
    {
        maxHealth = databaseMaxHealth;
        currentHealth = maxHealth;
        moveSpeed = databaseMoveSpeed;
    }

    void Update()
    {
        if (player == null || isAttacking || isDead || isMovementLocked) return;

        float dist = Vector2.Distance(transform.position, player.position);

        if (!isActivated && dist <= activationRange)
            ActivateBoss();

        if (!isActivated)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 dir = (player.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(dir.x * moveSpeed, rb.linearVelocity.y);

        if (dir.x != 0)
        {
            float scaleX = Mathf.Sign(dir.x) * Mathf.Abs(originalScale.x);
            transform.localScale = new Vector3(scaleX, originalScale.y, originalScale.z);
        }

        if (Time.time < nextAttackReadyTime) return;

        if (!isPhase2 && !isPhase3)
            Phase1(dist);
        else if (isPhase2 && !isPhase3)
            Phase2(dist);
    }

    void Phase1(float dist)
    {
        if (dist < safeDistance && !isRetreating)
        {
            StartCoroutine(RetreatAndRanged());
            return;
        }

        if (Time.time >= nextSlamTime && dist > 2.5f && dist <= 6f)
        {
            StartCoroutine(GroundSlam());
        }
        else if (Time.time >= nextBarrageTime && dist > 3.5f)
        {
            StartCoroutine(CrystalBarrage());
        }
        else if (Time.time >= nextSummonTime && summonEnemyPrefab != null)
        {
            StartCoroutine(SummonEnemy());
        }
    }

    void Phase2(float dist)
    {
        if (Time.time >= nextStormTime)
        {
            StartCoroutine(CrystalStorm());
        }
        else if (Time.time >= nextExecutionTime && dist > 3f)
        {
            StartCoroutine(Execution());
        }
    }

    void SetGlobalCooldown()
    {
        nextAttackReadyTime = Time.time + globalAttackCooldown;
    }

    IEnumerator RetreatAndRanged()
    {
        isAttacking = true;
        isRetreating = true;
        rb.linearVelocity = Vector2.zero;

        Vector2 retreatDir = (transform.position - player.position).normalized;
        float retreatTime = 0f;
        float retreatDuration = 0.5f;
        float retreatSpeed = moveSpeed * 2f;

        while (retreatTime < retreatDuration)
        {
            rb.linearVelocity = new Vector2(retreatDir.x * retreatSpeed, rb.linearVelocity.y);
            retreatTime += Time.deltaTime;
            yield return null;
        }
        rb.linearVelocity = Vector2.zero;
        isRetreating = false;

        if (Time.time >= nextBarrageTime)
        {
            yield return StartCoroutine(CrystalBarrage());
        }
        else
        {
            isAttacking = false;
            SetGlobalCooldown();
        }
    }

    IEnumerator GroundSlam()
    {
        isAttacking = true;
        nextSlamTime = Time.time + slamCooldown;
        rb.linearVelocity = Vector2.zero;

        sr.color = new Color(1f, 0.5f, 1f);
        yield return new WaitForSeconds(0.6f);

        for (int i = 0; i < slamWaveCount; i++)
        {
            if (shockwavePrefab != null)
                Instantiate(shockwavePrefab, transform.position, Quaternion.identity);

            float radius = 1.5f + i * 1.5f;
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);
            foreach (var hit in hits)
                if (hit.CompareTag("Player"))
                    hit.GetComponent<Health>()?.TakeDamage((int)slamDamage);

            yield return new WaitForSeconds(slamWaveDelay);
        }

        sr.color = Color.white;
        isAttacking = false;
        SetGlobalCooldown();
    }

    IEnumerator CrystalBarrage()
    {
        isAttacking = true;
        nextBarrageTime = Time.time + barrageCooldown;
        rb.linearVelocity = Vector2.zero;

        sr.color = new Color(0.8f, 0.4f, 1f);
        yield return new WaitForSeconds(0.5f);

        float dir = transform.localScale.x > 0 ? 1f : -1f;
        Vector2 start = (Vector2)transform.position + new Vector2(dir * 2.0f, -0.5f);
        GameObject[] spawnedSpikes = new GameObject[barrageCount];

        for (int i = 0; i < barrageCount; i++)
        {
            Vector2 pos = start + new Vector2(i * barrageSpacing * dir, 0);
            if (crystalSpikePrefab != null)
            {
                spawnedSpikes[i] = Instantiate(crystalSpikePrefab, pos, Quaternion.identity);
                Destroy(spawnedSpikes[i], barrageDelay + 0.2f);
            }
        }

        yield return new WaitForSeconds(barrageDelay);

        for (int i = 0; i < barrageCount; i++)
        {
            if (spawnedSpikes[i] != null)
            {
                Collider2D[] hits = Physics2D.OverlapCircleAll(spawnedSpikes[i].transform.position, 0.6f);
                foreach (var hit in hits)
                {
                    if (hit.CompareTag("Player"))
                        hit.GetComponent<Health>()?.TakeDamage((int)barrageDamage);
                }
            }
        }

        sr.color = Color.white;
        isAttacking = false;
        SetGlobalCooldown();
    }

    IEnumerator Execution()
    {
        isAttacking = true;
        nextExecutionTime = Time.time + executionCooldown;
        rb.linearVelocity = Vector2.zero;

        sr.color = Color.red;
        yield return new WaitForSeconds(0.5f);

        if (executionMarkerPrefab != null && player != null)
        {
            Vector3 pos = new Vector3(player.position.x, player.position.y + 2f, 0);
            Instantiate(executionMarkerPrefab, pos, Quaternion.identity);
        }

        sr.color = Color.white;
        isAttacking = false;
        SetGlobalCooldown();
    }

    IEnumerator CrystalStorm()
    {
        isAttacking = true;
        nextStormTime = Time.time + stormCooldown;
        rb.linearVelocity = Vector2.zero;

        sr.color = new Color(0.5f, 0f, 1f);
        yield return new WaitForSeconds(0.8f);

        if (crystalPrefab != null)
        {
            float step = 360f / stormCrystalCount;
            for (int i = 0; i < stormCrystalCount; i++)
            {
                float angle = i * step + Random.Range(0f, 30f);
                Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
                GameObject c = Instantiate(crystalPrefab, transform.position, Quaternion.identity);
                CrystalProjectile proj = c.GetComponent<CrystalProjectile>();
                if (proj != null) proj.Initialize(dir, (int)stormDamage);
            }
        }

        sr.color = Color.white;
        isAttacking = false;
        SetGlobalCooldown();
    }

    IEnumerator SummonEnemy()
    {
        isAttacking = true;
        nextSummonTime = Time.time + summonCooldown;

        if (summonEnemyPrefab != null)
        {
            Vector2 pos = (Vector2)transform.position + new Vector2(Random.Range(-2f, 2f), 1f);
            Instantiate(summonEnemyPrefab, pos, Quaternion.identity);
        }
        yield return new WaitForSeconds(0.5f);
        isAttacking = false;
        SetGlobalCooldown();
    }

    void ActivateBoss()
    {
        isActivated = true;
        StartCoroutine(ActivationEffect());
    }

    IEnumerator ActivationEffect()
    {
        for (int i = 0; i < 3; i++)
        {
            sr.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            sr.color = Color.white;
            yield return new WaitForSeconds(0.1f);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;
        currentHealth -= damage;
        float p = (float)currentHealth / maxHealth;

        if (!isPhase3 && p <= phase3Threshold)
            StartCoroutine(TransitionToPhase3());
        else if (!isPhase2 && !isPhase3 && p <= phase2Threshold)
            StartCoroutine(TransitionToPhase2());

        if (currentHealth <= 0) Die();
    }

    IEnumerator TransitionToPhase2()
    {
        isPhase2 = true;
        isAttacking = true;
        rb.linearVelocity = Vector2.zero;

        for (int i = 0; i < 5; i++)
        {
            sr.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            sr.color = Color.white;
            yield return new WaitForSeconds(0.1f);
        }

        sr.sprite = phase2Sprite;
        moveSpeed = 4f;
        sr.color = new Color(1f, 0.7f, 0.7f);

        isAttacking = false;
        SetGlobalCooldown();
        Debug.Log("Фаза 2 активирована");
    }

    IEnumerator TransitionToPhase3()
    {
        isPhase3 = true;
        isAttacking = true;
        rb.linearVelocity = Vector2.zero;

        for (int i = 0; i < 8; i++)
        {
            sr.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            sr.color = Color.gray;
            yield return new WaitForSeconds(0.1f);
        }

        sr.sprite = phase3Sprite;
        sr.color = Color.gray;
        moveSpeed = 0;

        isAttacking = false;
        Debug.Log("Фаза 3 активирована");
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("Босс побеждён!");
        Destroy(gameObject, 2f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, safeDistance);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, activationRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 3f);
    }
}