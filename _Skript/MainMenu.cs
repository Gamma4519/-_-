using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Кнопки")]
    public Button startButton;
    public Button testButton;
    public Button profileButton;
    public Button quitButton;

    [Header("Профили")]
    public ProfileMenuUI profileMenuUI;

    [Header("Эффекты")]
    public GameObject fadePanel;

    void Start()
    {
        if (startButton != null)
            startButton.onClick.AddListener(StartGame);

        if (testButton != null)
            testButton.onClick.AddListener(OpenTestScene);

        if (profileButton != null)
            profileButton.onClick.AddListener(OpenProfileMenu);

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);

        if (fadePanel != null)
            fadePanel.SetActive(false);
    }

    void OpenProfileMenu()
    {
        if (profileMenuUI != null)
            profileMenuUI.Show();
        else
            Debug.LogError("[Auth] Не назначен ProfileMenuUI в MainMenu.");
    }

    // Start is gated by authentication: the user must register a name or
    // explicitly select an existing profile before entering the level.
    void StartGame()
    {
        if (profileMenuUI == null)
        {
            Debug.LogError("[Auth] Невозможно начать игру: ProfileMenuUI не назначен.");
            return;
        }

        profileMenuUI.ShowForLogin(StartAfterAuthentication);
    }

    void StartAfterAuthentication()
    {
        StartCoroutine(LoadScene("Level1_Metro"));
    }

    void OpenTestScene()
    {
        StartCoroutine(LoadScene("Tests"));
    }

    IEnumerator LoadScene(string sceneName)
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

        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(sceneName);
    }

    void QuitGame()
    {
        Application.Quit();
    }
}