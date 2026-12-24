using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [Header("Настройки")]
    public float moveSpeed = 7f;
    public float jumpForce = 12f;
    public Transform groundCheckPoint;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    
    private Rigidbody2D rb;
    private float moveInput;
    private bool isGrounded;
    private bool facingRight = true;
    
    // ДЛЯ ДЕБАФФА
    private bool isControlsInverted = false;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
        
        if (groundCheckPoint == null)
        {
            groundCheckPoint = transform.Find("GroundCheck");
        }
    }
    
    void Update()
    {
        // Проверка земли
        isGrounded = Physics2D.OverlapCircle(groundCheckPoint.position, groundCheckRadius, groundLayer);
        
        // Прыжок
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
        
        // Получаем ввод для движения
        moveInput = Input.GetAxisRaw("Horizontal");
        
        // ПРИМЕНЯЕМ ИНВЕРСИЮ
        float actualInput = moveInput;
        if (isControlsInverted)
        {
            actualInput = -moveInput;
        }
        
        // Поворот спрайта (без инверсии, спрайт должен смотреть в сторону движения)
        if (moveInput != 0)
        {
            if (moveInput > 0 && !facingRight) Flip();
            else if (moveInput < 0 && facingRight) Flip();
        }
    }
    
    void FixedUpdate()
    {
        // Применяем движение с учётом инверсии
        float actualInput = moveInput;
        if (isControlsInverted)
        {
            actualInput = -moveInput;
        }
        rb.linearVelocity = new Vector2(actualInput * moveSpeed, rb.linearVelocity.y);
    }
    
    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
    
    // МЕТОД ДЛЯ ДЕБАФФА (вызывается из волны)
    public void ApplyDebuff()
    {
        if (!isControlsInverted)
        {
            StartCoroutine(DebuffRoutine());
        }
    }
    
    IEnumerator DebuffRoutine()
    {
        isControlsInverted = true;
        
        // Визуальный эффект
        if (spriteRenderer != null)
            spriteRenderer.color = Color.magenta;
        
        Debug.Log("🌀 Управление инвертировано на 3 секунды!");
        
        yield return new WaitForSeconds(3f);
        
        isControlsInverted = false;
        
        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;
        
        Debug.Log("✅ Управление восстановлено!");
    }
    
    void OnDrawGizmosSelected()
    {
        if (groundCheckPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheckPoint.position, groundCheckRadius);
        }
    }
}