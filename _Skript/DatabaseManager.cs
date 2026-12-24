using System.IO;
using SQLite;
using UnityEngine;

public class DatabaseManager : MonoBehaviour
{
    public static DatabaseManager Instance { get; private set; }

    [SerializeField] private string dbFileName = "game_db.db";
    public SQLiteConnection Connection { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitDatabase();
    }

    private void InitDatabase()
    {
        string sourcePath = Path.Combine(Application.streamingAssetsPath, dbFileName);
        string targetPath = Path.Combine(Application.persistentDataPath, dbFileName);

        // При первом запуске копируем шаблон БД в папку, доступную для записи
        if (!File.Exists(targetPath))
        {
            if (!File.Exists(sourcePath))
            {
                Debug.LogError($"[DB] Не найден шаблон БД: {sourcePath}");
                return;
            }
            File.Copy(sourcePath, targetPath, overwrite: false);
        }

        Connection = new SQLiteConnection(targetPath);
        Connection.Execute("PRAGMA foreign_keys = ON;");

        Debug.Log($"[DB] Успешно подключено к: {targetPath}");
    }

    private void OnDestroy()
    {
        Connection?.Dispose();
    }
}