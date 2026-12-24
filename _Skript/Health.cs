using UnityEngine;
using System.Collections;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public bool flashOnHit = true;
    public Color hitColor = Color.red;
    public float flashDuration = 0.1f;

    private SpriteRenderer spriteRenderer;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        if (flashOnHit && spriteRenderer != null)
        {
            StartCoroutine(FlashRoutine());
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    IEnumerator FlashRoutine()
    {
        spriteRenderer.color = hitColor;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = Color.white;
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log($"{gameObject.name} умер");

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        if (CompareTag("Player"))
        {
            CheckpointManager.Instance?.Respawn();
        }
        else
        {
            GetComponent<EnemyDrop>()?.DropReward();
            Destroy(gameObject, 0.5f);
        }
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
    }

    public void ResetHealth()
    {
        isDead = false;
        currentHealth = maxHealth;
        if (spriteRenderer != null) spriteRenderer.color = Color.white;
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = true;
    }
}