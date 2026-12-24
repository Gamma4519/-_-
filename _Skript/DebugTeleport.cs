using UnityEngine;
using UnityEngine.SceneManagement;

public class DebugTeleport : MonoBehaviour
{
    [System.Serializable]
    public struct TeleportScene
    {
        public string locationName; // Название локации (для инспектора)
        public KeyCode hotkey;      // Кнопка (F1, F2...)
        public string sceneName;    // Точное имя сцены, как в Build Settings
    }

    [Header("Настройки переходов по кнопкам")]
    public TeleportScene[] teleportScenes;

    void Awake()
    {
        // Делаем объект неуничтожаемым, чтобы он работал на всех сценах
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        // Проверяем нажатие горячих клавиш
        for (int i = 0; i < teleportScenes.Length; i++)
        {
            if (Input.GetKeyDown(teleportScenes[i].hotkey))
            {
                SwitchScene(teleportScenes[i].sceneName);
                break;
            }
        }
    }

    private void SwitchScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogWarning("[DebugTeleport] Имя сцены не указано!");
            return;
        }

        Debug.Log($"[Защита] Загрузка сцены: {sceneName}");
        
        // Подписываемся на событие завершения загрузки сцены, чтобы сразу применить апгрейды
        SceneManager.sceneLoaded += OnSceneLoaded;

        // Мгновенно загружаем сцену (как в LevelPortal)
        SceneManager.LoadScene(sceneName);
    }

    // Этот метод автоматически сработает СРАЗУ после загрузки новой сцены
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"[Защита] Сцена {scene.name} успешно загружена. Обновляем параметры игрока...");

        // Принудительно заставляем UpgradeManager найти нового игрока на этой сцене и выдать ему прокачанные ХП/Урон
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.ApplyUpgradesToPlayer();
        }

        // Обязательно отписываемся от события, чтобы метод не плодился в памяти
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}