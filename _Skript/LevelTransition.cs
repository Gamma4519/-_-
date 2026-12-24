using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelTransition : MonoBehaviour
{
    public string targetSceneName;
    public string targetSpawnPoint;
    public GameObject transitionEffect;
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Сохраняем прогресс
            PlayerPrefs.SetString("LastScene", targetSceneName);
            PlayerPrefs.SetString("LastSpawnPoint", targetSpawnPoint);
            PlayerPrefs.Save();
            
            // Эффект перехода
            if (transitionEffect != null)
                Instantiate(transitionEffect, transform.position, Quaternion.identity);
            
            // Загружаем следующий уровень
            StartCoroutine(LoadNextLevel());
        }
    }
    
    System.Collections.IEnumerator LoadNextLevel()
    {
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(targetSceneName);
    }
}
