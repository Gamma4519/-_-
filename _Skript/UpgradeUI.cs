using UnityEngine;
using UnityEngine.UI;

public class UpgradeUI : MonoBehaviour
{
    public static UpgradeUI Instance;

    public GameObject panel;
    public Text healthLevelText;
    public Text damageLevelText;
    public Text cooldownLevelText;
    public Text healthCostText;
    public Text damageCostText;
    public Text cooldownCostText;
    public Text bescText;
    public Button healthButton;
    public Button damageButton;
    public Button cooldownButton;
    public Button closeButton;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        healthButton.onClick.RemoveAllListeners();
        damageButton.onClick.RemoveAllListeners();
        cooldownButton.onClick.RemoveAllListeners();
        closeButton.onClick.RemoveAllListeners();

        healthButton.onClick.AddListener(PressHealth);
        damageButton.onClick.AddListener(PressDamage);
        cooldownButton.onClick.AddListener(PressCooldown);
        closeButton.onClick.AddListener(Hide);

        panel.SetActive(false);
    }

    private UpgradeManager GetManager()
    {
        if (UpgradeManager.Instance == null)
        {
            UpgradeManager.Instance = Object.FindAnyObjectByType<UpgradeManager>();
        }
        return UpgradeManager.Instance;
    }

    public void PressHealth()
    {
        var um = GetManager();
        if (um != null)
        {
            um.UpgradeHealth();
            UpdateUI();
        }
    }

    public void PressDamage()
    {
        var um = GetManager();
        if (um != null)
        {
            um.UpgradeDamage();
            UpdateUI();
        }
    }

    public void PressCooldown()
    {
        var um = GetManager();
        if (um != null)
        {
            um.UpgradeCooldown();
            UpdateUI();
        }
    }

    public void UpdateUI()
    {
        var um = GetManager();
        if (um == null) return;

        // Выводим только РЕАЛЬНЫЕ данные из менеджера без хардкода
        int currentBesc = um.besc;
        int hLevel = um.healthLevel;
        int dLevel = um.damageLevel;
        int cLevel = um.cooldownLevel;

        int hCost = um.GetHealthCost();
        int dCost = um.GetDamageCost();
        int cCost = um.GetCooldownCost();

        if (healthLevelText != null) healthLevelText.text = $"♥ ЗДОРОВЬЕ | {hLevel}";
        if (damageLevelText != null) damageLevelText.text = $"⚔ УРОН | {dLevel}";
        if (cooldownLevelText != null) cooldownLevelText.text = $"⟳ СПОСОБНОСТЬ | {cLevel}";

        if (healthCostText != null) healthCostText.text = $"Стоимость: {hCost}";
        if (damageCostText != null) damageCostText.text = $"Стоимость: {dCost}";
        if (cooldownCostText != null) cooldownCostText.text = $"Стоимость: {cCost}";

        if (bescText != null) bescText.text = $"💎 БЕСК: {currentBesc}";

        // Жесткое включение кнопок
        if (healthButton != null) healthButton.interactable = (currentBesc >= hCost);
        if (damageButton != null) damageButton.interactable = (currentBesc >= dCost);
        if (cooldownButton != null) cooldownButton.interactable = (currentBesc >= cCost);
    }

    public void Show()
    {
        UpdateUI();
        panel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Hide()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (panel.activeSelf && Input.GetKeyDown(KeyCode.Escape))
        {
            Hide();
        }
    }
}