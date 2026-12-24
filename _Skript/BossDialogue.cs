/* using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BossDialogue : MonoBehaviour
{
    [Header("UI Компоненты")]
    public GameObject dialoguePanel;
    public Text dialogueText;
    public Text speakerNameText;
    public Image backgroundImage;
    
    [Header("Фоны для панели")]
    public Sprite defaultBackground;
    public Sprite phase2Background;
    public Sprite phase3Background;
    
    [Header("Настройки")]
    public float textSpeed = 0.05f;
    public float delayBetweenLines = 2f;
    
    [Header("Пропуск")]
    public KeyCode skipKey = KeyCode.Space;
    public KeyCode skipKeyAlt = KeyCode.Return;
    
    private bool isPlaying = false;
    private bool isSkipping = false;
    private Coroutine currentDialogue;
    
    void Start()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
        
        if (backgroundImage != null && defaultBackground != null)
            backgroundImage.sprite = defaultBackground;
    }
    
    public void ShowDialogue(string[] lines, string speakerName, string phaseType = "default")
    {
        if (isPlaying)
        {
            // Если диалог уже идёт, пропускаем его при повторном вызове
            Skip();
        }
        
        SetBackground(phaseType);
        
        if (currentDialogue != null)
            StopCoroutine(currentDialogue);
        
        currentDialogue = StartCoroutine(PlayDialogue(lines, speakerName));
    }
    
    void SetBackground(string phaseType)
    {
        if (backgroundImage == null) return;
        
        switch (phaseType)
        {
            case "phase2":
                if (phase2Background != null)
                    backgroundImage.sprite = phase2Background;
                break;
            case "phase3":
                if (phase3Background != null)
                    backgroundImage.sprite = phase3Background;
                break;
            default:
                if (defaultBackground != null)
                    backgroundImage.sprite = defaultBackground;
                break;
        }
    }
    
    IEnumerator PlayDialogue(string[] lines, string speakerName)
    {
        isPlaying = true;
        isSkipping = false;
        
        if (speakerNameText != null)
            speakerNameText.text = speakerName;
        
        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);
        
        LockMovement(true);
        
        foreach (string line in lines)
        {
            if (CheckSkip())
            {
                break;
            }
            
            yield return StartCoroutine(ShowLineWithSkip(line));
            yield return new WaitForSeconds(delayBetweenLines);
        }
        
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
        
        LockMovement(false);
        isPlaying = false;
        currentDialogue = null;
    }
    
    IEnumerator ShowLineWithSkip(string line)
    {
        if (dialogueText == null) yield break;
        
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
            
            if (Input.GetKeyDown(skipKey) || Input.GetKeyDown(skipKeyAlt))
            {
                isSkipping = true;
                break;
            }
            
            yield return null;
        }
        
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
            Debug.Log("Диалог пропущен!");
            return true;
        }
        return false;
    }
    
    void LockMovement(bool lockMovement)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerMovement movement = player.GetComponent<PlayerMovement>();
            if (movement != null) movement.enabled = !lockMovement;
            
            PlayerAttack attack = player.GetComponent<PlayerAttack>();
            if (attack != null) attack.enabled = !lockMovement;
            
            EMIAbility ability = player.GetComponent<EMIAbility>();
            if (ability != null) ability.enabled = !lockMovement;
        }
        
        BossKaishern boss = FindFirstObjectByType<BossKaishern>();
        if (boss != null)
        {
            boss.SetMovementLock(lockMovement);
        }
    }
    
    public void Skip()
    {
        if (isPlaying)
        {
            isSkipping = true;
        }
    }
    
    public bool IsPlaying()
    {
        return isPlaying;
    }
} */