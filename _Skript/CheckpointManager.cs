using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance;

    [Header("Перетащи сюда игрока")]
    public Transform player;
    public Health playerHealth;

    private int lastCheckpointID = -1;
    private Vector3 lastCheckpointPos;
    private bool hasSavedCheckpoint = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (player == null)
        {
            GameObject playerGO = GameObject.FindGameObjectWithTag("Player");
            if (playerGO != null)
            {
                player = playerGO.transform;
                if (playerHealth == null) playerHealth = playerGO.GetComponent<Health>();
            }
        }

        if (PlayerPrefs.HasKey("LastCheckpointID") && PlayerPrefs.HasKey("CP_X") && PlayerPrefs.HasKey("CP_Y"))
        {
            lastCheckpointID = PlayerPrefs.GetInt("LastCheckpointID");
            float x = PlayerPrefs.GetFloat("CP_X");
            float y = PlayerPrefs.GetFloat("CP_Y");
            float z = player != null ? player.position.z : 0f;

            lastCheckpointPos = new Vector3(x, y, z);
            hasSavedCheckpoint = true;

            if (player != null && lastCheckpointPos != Vector3.zero)
            {
                player.position = lastCheckpointPos;
                Debug.Log($"Игрок успешно перемещен на сохраненный чекпоинт {lastCheckpointID}");
            }
        }
    }

    public void SaveCheckpoint(int id, Vector3 pos)
    {
        lastCheckpointID = id;
        lastCheckpointPos = pos;
        hasSavedCheckpoint = true;

        PlayerPrefs.SetInt("LastCheckpointID", id);
        PlayerPrefs.SetFloat("CP_X", pos.x);
        PlayerPrefs.SetFloat("CP_Y", pos.y);
        PlayerPrefs.Save();

        if (GameDbSync.IsReady())
        {
            int levelId = GameDbSync.ResolveLevelId(SceneManager.GetActiveScene().name);
            GameDbSync.SaveProgress(GameDbSync.ActiveProfileId, levelId, id);
        }

        Debug.Log($"Чекпоинт {id} сохранён на {pos}");
    }

    public void Respawn()
    {
        if (player == null)
        {
            GameObject playerGO = GameObject.FindGameObjectWithTag("Player");
            if (playerGO != null) player = playerGO.transform;
        }

        if (player == null) return;

        if (!hasSavedCheckpoint)
        {
            Debug.Log("Нет активных чекпоинтов для респавна.");
            if (playerHealth != null) playerHealth.ResetHealth();
            return;
        }

        player.position = lastCheckpointPos;

        if (playerHealth == null) playerHealth = player.GetComponent<Health>();
        if (playerHealth != null) playerHealth.ResetHealth();

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        Debug.Log($"Респавн на чекпоинте {lastCheckpointID}");
    }

    public int GetLastCheckpointID()
    {
        return lastCheckpointID;
    }
}