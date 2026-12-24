using UnityEngine;

public class ExecutionMarker : MonoBehaviour
{
    public int damage = 35;
    public GameObject crystalPrefab; // падающий кристалл
    public float lifeTime = 1f;

    private Vector3 originalScale;
    private float elapsed = 0f;

    void Start()
    {
        originalScale = transform.localScale;
        transform.localScale = Vector3.zero;
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        float t = lifeTime > 0f ? Mathf.Clamp01(elapsed / lifeTime) : 1f;
        transform.localScale = Vector3.Lerp(Vector3.zero, originalScale, t);
    }

    void OnDestroy()
    {
        if (crystalPrefab != null)
            Instantiate(crystalPrefab, transform.position, Quaternion.identity);
    }
}