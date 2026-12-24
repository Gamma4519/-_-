using UnityEngine;

public class FallingCrystal : MonoBehaviour
{
    public int damage = 35;
    public float destroyAfterLanding = 3f;
    private bool hasLanded = false;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasLanded) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            Health hp = collision.gameObject.GetComponent<Health>();
            if (hp != null) hp.TakeDamage(damage);
        }

        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Player"))
        {
            hasLanded = true;
            GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
            Destroy(gameObject, destroyAfterLanding);
        }
    }
}