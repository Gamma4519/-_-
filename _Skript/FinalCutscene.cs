using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class FinalCutscene : MonoBehaviour
{
    [Header("Изображения")]
    public Sprite exitImage;      // Картинка выхода (светлая)
    public Sprite darkImage;      // Тёмная картинка (потеря сознания)
    
    [Header("UI")]
    public Image cutsceneImage;
    public Text cutsceneText;
    public GameObject cutscenePanel;
    
    [Header("Текст")]
    public string finalMessage = "КОНЕЦ ДЕМОНСТРАЦИИ";
    
    [Header("Тайминги")]
    public float showExitImageTime = 2f;
    public float fadeToDarkTime = 1f;
    public float showTextTime = 2f;
    public float waitBeforeExit = 3f;  // Время показа текста перед выходом
    
    [Header("Завершение")]
    public bool returnToMainMenu = true;  // Возврат в главное меню
    public bool quitGame = false;         // Выход из игры
    
    private bool isPlaying = false;
    
    void Start()
    {
        if (cutscenePanel != null)
            cutscenePanel.SetActive(false);
    }
    
    public void StartFinalCutscene()
    {
        if (!isPlaying)
            StartCoroutine(PlayFinalCutscene());
    }
    
    IEnumerator PlayFinalCutscene()
    {
        isPlaying = true;
        
        // Блокируем управление
        LockPlayer(true);
        
        cutscenePanel.SetActive(true);
        
        // 1. ПОКАЗЫВАЕМ КАРТИНКУ ВЫХОДА
        if (exitImage != null && cutsceneImage != null)
        {
            cutsceneImage.sprite = exitImage;
            cutsceneImage.color = Color.white;
        }
        
        yield return new WaitForSeconds(showExitImageTime);
        
        // 2. ЗАТЕМНЕНИЕ (персонаж теряет сознание)
        float elapsed = 0f;
        if (cutsceneImage != null)
        {
            while (elapsed < fadeToDarkTime)
            {
                float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeToDarkTime);
                Color color = cutsceneImage.color;
                color.a = alpha;
                cutsceneImage.color = color;
                elapsed += Time.deltaTime;
                yield return null;
            }
        }
        
        // Меняем на тёмную картинку
        if (darkImage != null && cutsceneImage != null)
        {
            cutsceneImage.sprite = darkImage;
            cutsceneImage.color = Color.white;
        }
        
        yield return new WaitForSeconds(0.5f);
        
        // 3. ПОКАЗЫВАЕМ ТЕКСТ "КОНЕЦ ДЕМОНСТРАЦИИ"
        if (cutsceneText != null)
        {
            cutsceneText.text = finalMessage;
            cutsceneText.gameObject.SetActive(true);
        }
        
        yield return new WaitForSeconds(showTextTime);
        
        // 4. ЗАВЕРШЕНИЕ ИГРЫ
        yield return new WaitForSeconds(waitBeforeExit);
        
        if (quitGame)
        {
            Debug.Log("Выход из игры...");
            Application.Quit();
            
            // Для теста в редакторе (остановка play mode)
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #endif
        }
        else if (returnToMainMenu)
        {
            Debug.Log("Возврат в главное меню...");
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }
    }
    
    void LockPlayer(bool lockMovement)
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
    }
}