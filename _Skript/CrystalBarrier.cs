using UnityEngine;

public class CrystalBarrier : MonoBehaviour
{
    public GameObject crystalGrid;
    
    public void DestroyBarrier()
    {
        if (crystalGrid != null)
        {
            // Эффект исчезновения (опционально)
            StartCoroutine(FadeOutAndDestroy());
        }
    }
    
    System.Collections.IEnumerator FadeOutAndDestroy()
    {
        SpriteRenderer sr = crystalGrid.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            float duration = 0.5f;
            float elapsed = 0f;
            Color color = sr.color;
            
            while (elapsed < duration)
            {
                color.a = Mathf.Lerp(1f, 0f, elapsed / duration);
                sr.color = color;
                elapsed += Time.deltaTime;
                yield return null;
            }
            
            color.a = 0f;
            sr.color = color;
        }
        
        Destroy(crystalGrid);
        Debug.Log("Кристаллическая стена исчезла!");
    }
}