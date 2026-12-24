using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Настройки камеры")]
    public Transform target;           // За кем следим (игрок)
    public float smoothSpeed = 0.125f; // Плавность
    public Vector3 offset = new Vector3(0, 0, -10); // Смещение

    void LateUpdate()
    {
        if (target == null) return;
        
        // Желаемая позиция камеры
        Vector3 desiredPosition = target.position + offset;
        
        // Плавное движение камеры
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        
        // Устанавливаем позицию
        transform.position = smoothedPosition;
    }
}