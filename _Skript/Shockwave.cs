using UnityEngine;

public class Shockwave : MonoBehaviour
{
    public float expandSpeed = 8f;   // скорость расширения
    public float fadeSpeed = 2f;     // скорость исчезновения
    public float maxScale = 5f;      // максимальный размер

    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        transform.localScale = Vector3.zero;
        Destroy(gameObject, maxScale / expandSpeed); // самоуничтожится после расширения
    }

    void Update()
    {
        // Увеличиваем масштаб
        float newScale = Mathf.Min(transform.localScale.x + expandSpeed * Time.deltaTime, maxScale);
        transform.localScale = new Vector3(newScale, newScale, 1f);
        
        // Плавно уменьшаем прозрачность
        Color color = sr.color;
        color.a = Mathf.Lerp(1f, 0f, transform.localScale.x / maxScale);
        sr.color = color;
    }
}