using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MerchantMoro : MonoBehaviour
{
    [Header("UI")]
    public GameObject shopPanel;
    public Text bescText;
    public Text dialogueText;
    public GameObject promptUI;

    [Header("Кнопки")]
    public Button[] buyButtons;

    [Header("Ручное присваивание (перетащи сюда)")]
    public Health playerHealth;

    private bool playerInRange = false;
    private bool isShopOpen = false;

    void Start()
    {
        shopPanel.SetActive(false);
        if (promptUI != null) promptUI.SetActive(false);

        if (playerHealth == null)
            Debug.LogError("MerchantMoro: playerHealth не привязан в инспекторе!");

        if (dialogueText != null)
        {
            dialogueText.text = "П-Приветик, а у тебя есть Бески? Моро любить Бески! " +
                                "Бески блестят - Моро радоватся... Дай Моро Бески, а он тебе товар!";
        }
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E) && !isShopOpen)
            OpenShop();

        if (isShopOpen && Input.GetKeyDown(KeyCode.Escape))
            CloseShop();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (promptUI != null) promptUI.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (promptUI != null) promptUI.SetActive(false);
            if (isShopOpen) CloseShop();
        }
    }

    void OpenShop()
    {
        isShopOpen = true;
        shopPanel.SetActive(true);
        UpdateBescText();
        UpdateButtons();
        Time.timeScale = 0f;
    }

    void CloseShop()
    {
        isShopOpen = false;
        shopPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    void UpdateBescText()
    {
        if (bescText != null && UpgradeManager.Instance != null)
            bescText.text = $"💎 {UpgradeManager.Instance.besc}";
    }

    void UpdateButtons()
    {
        var um = UpgradeManager.Instance;
        if (um == null) return;

        int[] costs = { 350, 550, 300, 10000 };
        for (int i = 0; i < buyButtons.Length && i < costs.Length; i++)
        {
            if (buyButtons[i] != null)
                buyButtons[i].interactable = um.besc >= costs[i];
        }
    }

    public void BuyItem(int itemId)
    {
        var um = UpgradeManager.Instance;
        if (um == null || playerHealth == null) return;

        int cost = 0;
        bool bought = false;

        switch (itemId)
        {
            case 0:
                cost = 350;
                if (um.SpendBesc(cost)) { playerHealth.Heal(40); bought = true; }
                break;
            case 1:
                cost = 550;
                if (um.SpendBesc(cost)) { playerHealth.Die(); bought = true; }
                break;
            case 2:
                cost = 300;
                if (um.SpendBesc(cost)) { playerHealth.Heal(20); bought = true; }
                break;
            case 3:
                cost = 10000;
                if (um.SpendBesc(cost)) { playerHealth.Heal(1); bought = true; }
                break;
        }

        if (bought && GameDbSync.IsReady())
        {
            int levelId = GameDbSync.ResolveLevelId(SceneManager.GetActiveScene().name);
            GameDbSync.RecordPurchase(GameDbSync.ActiveProfileId, levelId, itemId + 1, cost, 1);
        }

        UpdateBescText();
        UpdateButtons();

        if (bought && dialogueText != null && itemId >= 0 && itemId < 4)
        {
            string[] reactions = {
                "Ха! Хороший выбор! Моро любить хлеб!",
                "Ой... Ты серьёзно? Ну, ты сам выбрал...",
                "Бинты? Моро бинты собирал с мёртвых! Теплые...",
                "Хе-хе-хе... ЧЕРВИ! Моро любить червей! Они такие скользкие!"
            };
            dialogueText.text = reactions[itemId];
        }
    }
}