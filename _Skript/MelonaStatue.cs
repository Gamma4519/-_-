using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MelonaStatue : MonoBehaviour
{
    [Header("Диалог")]
    public GameObject dialoguePanel;
    public Text dialogueText;
    public string[] lines;
    public float textSpeed = 0.05f;
    public float delayBetweenLines = 1.5f;
    
    [Header("Эффекты")]
    public ParticleSystem glowEffect;
    
    [Header("Пропуск")]
    public KeyCode skipLineKey = KeyCode.Space;      // Пропустить текущую строку
    public KeyCode skipAllKey = KeyCode.Escape;      // Пропустить весь диалог
    
    private bool isActivated = false;
    private bool isSkippingAll = false;
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isActivated)
        {
            StartCoroutine(ActivateStatue(other.gameObject));
        }
    }
    
    IEnumerator ActivateStatue(GameObject player)
    {
        isActivated = true;
        
        if (glowEffect != null)
            glowEffect.Play();
        
        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        if (movement != null) movement.enabled = false;
        
        dialoguePanel.SetActive(true);
        
        // Сбрасываем флаг пропуска всего диалога
        isSkippingAll = false;
        
        for (int i = 0; i < lines.Length; i++)
        {
            // Если нажат ESC — выходим из всего диалога
            if (isSkippingAll) break;
            
            yield return StartCoroutine(ShowLineWithSkip(lines[i]));
            
            // Задержка между строками (можно прервать клавишей Space)
            float elapsed = 0f;
            bool lineSkipped = false;
            
            while (elapsed < delayBetweenLines && !isSkippingAll && !lineSkipped)
            {
                elapsed += Time.deltaTime;
                
                // Пробел — пропустить текущую строку (перейти к следующей)
                if (Input.GetKeyDown(skipLineKey))
                {
                    lineSkipped = true;
                    break;
                }
                
                // Escape — пропустить весь диалог
                if (Input.GetKeyDown(skipAllKey))
                {
                    isSkippingAll = true;
                    break;
                }
                
                yield return null;
            }
        }
        
        dialoguePanel.SetActive(false);
        
        // Активация способности
        EMIAbility ability = player.GetComponent<EMIAbility>();
        if (ability != null)
        {
            ability.enabled = true;
            Debug.Log("✅ Способность Меллы активирована!");
        }
        
        if (movement != null) movement.enabled = true;
        GetComponent<Collider2D>().enabled = false;
    }
    
    IEnumerator ShowLineWithSkip(string line)
    {
        dialogueText.text = "";
        
        if (string.IsNullOrEmpty(line))
            yield break;
        
        int charIndex = 0;
        float timer = 0f;
        bool lineSkipped = false;
        
        while (charIndex < line.Length && !isSkippingAll && !lineSkipped)
        {
            timer += Time.deltaTime;
            if (timer >= textSpeed)
            {
                dialogueText.text += line[charIndex];
                charIndex++;
                timer = 0f;
            }
            
            // Пробел — дорезать текущую строку (показать всю сразу)
            if (Input.GetKeyDown(skipLineKey))
            {
                lineSkipped = true;
                break;
            }
            
            // Escape — пропустить весь диалог
            if (Input.GetKeyDown(skipAllKey))
            {
                isSkippingAll = true;
                break;
            }
            
            yield return null;
        }
        
        // Если строку пропустили — показываем её полностью
        if (lineSkipped && charIndex < line.Length)
        {
            dialogueText.text = line;
            yield return new WaitForSeconds(0.1f);
        }
    }
}