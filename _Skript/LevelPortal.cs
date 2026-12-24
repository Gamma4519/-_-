using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelPortal : MonoBehaviour
{
    public string targetScene;
    public GameObject fadePanel;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(LoadNextScene());
        }
    }

    System.Collections.IEnumerator LoadNextScene()
    {
        if (fadePanel != null)
        {
            fadePanel.SetActive(true);
            CanvasGroup cg = fadePanel.GetComponent<CanvasGroup>();
            if (cg == null) cg = fadePanel.AddComponent<CanvasGroup>();
            cg.alpha = 0;
            while (cg.alpha < 1)
            {
                cg.alpha += Time.deltaTime * 2;
                yield return null;
            }
        }
        SceneManager.LoadScene(targetScene);
    }
}