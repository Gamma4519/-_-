using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    public int damage = 20;  // ← ДОБАВЛЕНО поле урона
    public GameObject attackVisualPrefab;
    public Transform attackPoint;
    public float attackCooldown = 0.5f;

    private Animator animator;
    private float nextAttackTime = 0f;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && Time.time >= nextAttackTime)
        {
            Attack();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    void Attack()
    {
        if (animator != null)
            animator.SetTrigger("isAttacking");

        if (attackVisualPrefab != null && attackPoint != null)
        {
            float direction = transform.localScale.x;
            Quaternion rotation = (direction > 0) ? Quaternion.identity : Quaternion.Euler(0, 180, 0);
            GameObject visual = Instantiate(attackVisualPrefab, attackPoint.position, rotation);
            
            // Передаём урон в визуальный эффект
            AttackVisual attackVisualScript = visual.GetComponent<AttackVisual>();
            if (attackVisualScript != null)
            {
                attackVisualScript.damage = this.damage;
            }
        }
    }
}