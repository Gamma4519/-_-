using UnityEngine;

public class StartCutsceneTrigger : MonoBehaviour
{
    public TextCutscene cutscene;
    public float delay = 0.5f;

    void Start()
    {
        Debug.Log("StartCutsceneTrigger: запуск");
        
        // Отключаем управление игроком
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerMovement movement = player.GetComponent<PlayerMovement>();
            if (movement != null) movement.enabled = false;
            Debug.Log("Управление игроком отключено");
        }
        
        // Запускаем катсцену с задержкой
        Invoke("StartCutsceneDelayed", delay);
    }

    void StartCutsceneDelayed()
    {
        if (cutscene != null)
        {
            Debug.Log("Запуск катсцены...");
            cutscene.StartCutscene();
        }
        else
        {
            Debug.LogError("Cutscene не назначен в инспекторе!");
        }
    }
}