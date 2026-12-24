using UnityEngine;
using System.Collections;

public class FloorCollapse : MonoBehaviour
{
    public GameObject fadePanel; // чёрная панель (Image) на Canvas

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(CollapseAndLoad());
        }
    }

    IEnumerator CollapseAndLoad()
    {
        // Эффект тряски камеры (простой)
        Camera cam = Camera.main;
        Vector3 originalPos = cam.transform.position;
        for (int i = 0; i < 10; i++)
        {
            cam.transform.position = originalPos + new Vector3(Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f), 0);
            yield return new WaitForSeconds(0.05f);
        }
        cam.transform.position = originalPos;

        // Затемнение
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

        // Загрузка следующего уровня
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level2_Catacombs");
    }
}