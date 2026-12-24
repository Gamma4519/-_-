using UnityEngine;

public class InteractiveCrate : MonoBehaviour
{
    [Header("Настройки")]
    public KeyCode activateKey = KeyCode.E;
    public KeyCode deactivateKey = KeyCode.Q;  // Кнопка для выхода
    public float interactionRange = 1.5f;
    public GameObject activeVisual;    // Эффект активации (свечение)
    
    [Header("Состояния")]
    public bool isActive = false;
    public Sprite inactiveSprite;
    public Sprite activeSprite;
    
    private SpriteRenderer spriteRenderer;
    private BoxCollider2D boxCollider;
    private Transform player;
    private bool playerInRange = false;
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        boxCollider = GetComponent<BoxCollider2D>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        
        SetActive(false);
    }
    
    void Update()
    {
        if (player == null) return;
        
        float distance = Vector2.Distance(transform.position, player.position);
        playerInRange = distance <= interactionRange;
        
        // Активация по E
        if (playerInRange && Input.GetKeyDown(activateKey) && !isActive)
        {
            Activate();
        }
        
        // ДЕАКТИВАЦИЯ по Q (выход из укрытия)
        if (playerInRange && Input.GetKeyDown(deactivateKey) && isActive)
        {
            Deactivate();
        }
    }
    
    void Activate()
    {
        isActive = true;
        SetActive(true);
        
        if (activeVisual != null)
            activeVisual.SetActive(true);
        
        Debug.Log($"Ящик {gameObject.name} активирован (стена)");
    }
    
    void Deactivate()
    {
        isActive = false;
        SetActive(false);
        
        if (activeVisual != null)
            activeVisual.SetActive(false);
        
        Debug.Log($"Ящик {gameObject.name} деактивирован (снова прозрачный)");
    }
    
    void SetActive(bool active)
    {
        // Меняем спрайт
        if (activeSprite != null && inactiveSprite != null)
        {
            spriteRenderer.sprite = active ? activeSprite : inactiveSprite;
        }
        
        // Меняем прозрачность
        Color color = spriteRenderer.color;
        color.a = active ? 1f : 0.5f;
        spriteRenderer.color = color;
        
        // Включаем/выключаем коллайдер
        if (boxCollider != null)
            boxCollider.isTrigger = !active;
        
        // Меняем слой для взаимодействия с атакой
        gameObject.layer = active ? LayerMask.NameToLayer("Wall") : LayerMask.NameToLayer("Default");
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
}