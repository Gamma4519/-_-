using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public int checkpointID;
    public Sprite activeSprite;
    public Sprite inactiveSprite;
    public GameObject promptUI;
    public int rewardBesc = 100;

    private SpriteRenderer sr;
    private bool isActivated = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.sprite = inactiveSprite;
        if (promptUI != null) promptUI.SetActive(false);

        // Проверяем: если менеджер помнит, что этот чекпоинт был последним активным в сессии
        if (CheckpointManager.Instance != null && CheckpointManager.Instance.GetLastCheckpointID() == checkpointID)
        {
            isActivated = true;
            sr.sprite = activeSprite;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isActivated && promptUI != null)
        {
            promptUI.SetActive(true);
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // Активация кристалла (только один раз за сессию)
        if (!isActivated && Input.GetKeyDown(KeyCode.E))
        {
            isActivated = true;
            sr.sprite = activeSprite;
            if (promptUI != null) promptUI.SetActive(false);

            // Передаем данные в менеджер
            CheckpointManager.Instance?.SaveCheckpoint(checkpointID, transform.position);

            if (UpgradeManager.Instance != null)
                UpgradeManager.Instance.AddBesc(rewardBesc);

            Debug.Log($"Кристалл {checkpointID} активирован! +{rewardBesc} БЕСК");
        }

        // Открыть меню прокачки (всегда)
        if (Input.GetKeyDown(KeyCode.R))
        {
            UpgradeUI.Instance?.Show();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && promptUI != null)
        {
            promptUI.SetActive(false);
        }
    }
}