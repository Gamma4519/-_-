using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TextCutscene : MonoBehaviour
{
    [Header("UI Компоненты")]
    public GameObject textPanel;
    public Text dialogueText;
    
    [Header("Текст")]
    public string[] lines;
    public float textSpeed = 0.05f;
    public float delayBetweenLines = 1.5f;
    
    [Header("Пропуск")]
    public KeyCode skipKey = KeyCode.Space;    // Кнопка пропуска
    public KeyCode skipKeyAlt = KeyCode.Return; // Альтернативная кнопка (Enter)
    
    private bool isPlaying = false;
    private bool isSkipping = false;
    private Coroutine currentCoroutine;
    
    void Start()
    {
        if (textPanel != null)
            textPanel.SetActive(false);
    }
    
    public void StartCutscene()
    {
        if (!isPlaying)
        {
            if (currentCoroutine != null)
                StopCoroutine(currentCoroutine);
            currentCoroutine = StartCoroutine(PlayCutscene());
        }
    }
    
    IEnumerator PlayCutscene()
    {
        isPlaying = true;
        isSkipping = false;
        textPanel.SetActive(true);
        
        foreach (string line in lines)
        {
            // Проверяем пропуск перед каждой строкой
            if (CheckSkip())
            {
                break;
            }
            
            yield return StartCoroutine(ShowLineWithSkip(line));
            yield return new WaitForSeconds(delayBetweenLines);
        }
        
        textPanel.SetActive(false);
        isPlaying = false;
        
        // Включаем управление игроком
        EnablePlayerControl(true);
    }
    
    IEnumerator ShowLineWithSkip(string line)
    {
        dialogueText.text = "";
        
        if (string.IsNullOrEmpty(line))
            yield break;
        
        int charIndex = 0;
        float timer = 0f;
        
        while (charIndex < line.Length && !isSkipping)
        {
            timer += Time.deltaTime;
            if (timer >= textSpeed)
            {
                dialogueText.text += line[charIndex];
                charIndex++;
                timer = 0f;
            }
            
            // Проверяем пропуск во время печати строки
            if (Input.GetKeyDown(skipKey) || Input.GetKeyDown(skipKeyAlt))
            {
                isSkipping = true;
                break;
            }
            
            yield return null;
        }
        
        // Если пропустили — показываем всю строку сразу
        if (isSkipping && charIndex < line.Length)
        {
            dialogueText.text = line;
            yield return new WaitForSeconds(0.2f);
            isSkipping = false;
        }
    }
    
    bool CheckSkip()
    {
        if (Input.GetKeyDown(skipKey) || Input.GetKeyDown(skipKeyAlt))
        {
            Debug.Log("Катсцена пропущена!");
            return true;
        }
        return false;
    }
    
    void EnablePlayerControl(bool enable)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerMovement movement = player.GetComponent<PlayerMovement>();
            if (movement != null)
                movement.enabled = enable;
        }
    }
}