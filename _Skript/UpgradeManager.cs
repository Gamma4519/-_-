using UnityEngine;
using UnityEngine.SceneManagement;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance;

    [Header("Уровни улучшений")]
    public int healthLevel = 0;
    public int damageLevel = 0;
    public int cooldownLevel = 0;

    [Header("Валюта")]
    public int besc = 0;

    [Header("Базовые стоимости")]
    public int baseHealthCost = 250;
    public int baseDamageCost = 250;
    public int baseCooldownCost = 250;

    [Header("Множитель стоимости")]
    public float costMultiplier = 1.75f;

    private Health playerHealth;
    private PlayerAttack playerAttack;
    private EMIAbility playerAbility;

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
            return;
        }

        LoadData();
    }

    void Start()
    {
        ApplyUpgradesToPlayer();
    }

    private void FindPlayerComponents()
    {
        GameObject playerGO = GameObject.FindGameObjectWithTag("Player");
        if (playerGO != null)
        {
            playerHealth = playerGO.GetComponent<Health>();
            playerAttack = playerGO.GetComponent<PlayerAttack>();
            playerAbility = playerGO.GetComponent<EMIAbility>();
        }
    }

    public int GetHealthCost()
    {
        long calculatedCost = Mathf.RoundToInt(baseHealthCost * Mathf.Pow(costMultiplier, healthLevel));
        if (calculatedCost < 0 || calculatedCost > 2000000000) return 2000000000;
        return (int)calculatedCost;
    }

    public int GetDamageCost()
    {
        long calculatedCost = Mathf.RoundToInt(baseDamageCost * Mathf.Pow(costMultiplier, damageLevel));
        if (calculatedCost < 0 || calculatedCost > 2000000000) return 2000000000;
        return (int)calculatedCost;
    }

    public int GetCooldownCost()
    {
        long calculatedCost = Mathf.RoundToInt(baseCooldownCost * Mathf.Pow(costMultiplier, cooldownLevel));
        if (calculatedCost < 0 || calculatedCost > 2000000000) return 2000000000;
        return (int)calculatedCost;
    }

    public void UpgradeHealth()
    {
        FindPlayerComponents();
        int cost = GetHealthCost();
        if (besc >= cost)
        {
            besc -= cost;
            healthLevel++;
            SaveData();
            ApplyUpgradesToPlayer();
        }
    }

    public void UpgradeDamage()
    {
        FindPlayerComponents();
        int cost = GetDamageCost();
        if (besc >= cost)
        {
            besc -= cost;
            damageLevel++;
            SaveData();
            ApplyUpgradesToPlayer();
        }
    }

    public void UpgradeCooldown()
    {
        FindPlayerComponents();
        int cost = GetCooldownCost();
        if (besc >= cost)
        {
            besc -= cost;
            cooldownLevel++;
            SaveData();
            ApplyUpgradesToPlayer();
        }
    }

    public void ApplyUpgradesToPlayer()
    {
        FindPlayerComponents();

        if (playerHealth != null)
        {
            int newMaxHealth = 100 + healthLevel * 25;
            playerHealth.maxHealth = newMaxHealth;
            playerHealth.currentHealth = newMaxHealth;
        }

        if (playerAttack != null)
        {
            int newDamage = 20 + damageLevel * 5;
            playerAttack.damage = newDamage;
        }

        if (playerAbility != null)
        {
            float newCooldown = Mathf.Max(1f, 5f - cooldownLevel * 0.5f);
            playerAbility.cooldown = newCooldown;
        }
    }

    public void AddBesc(int amount)
    {
        if (amount <= 0) return;
        besc += amount;
        SaveData();
    }

    public bool SpendBesc(int amount)
    {
        if (amount < 0 || besc < amount) return false;
        besc -= amount;
        SaveData();
        return true;
    }

    public void SaveData()
    {
        PlayerPrefs.SetInt("HealthLevel", healthLevel);
        PlayerPrefs.SetInt("DamageLevel", damageLevel);
        PlayerPrefs.SetInt("CooldownLevel", cooldownLevel);
        PlayerPrefs.SetInt("Besc", besc);
        PlayerPrefs.Save();

        if (GameDbSync.IsReady())
        {
            int levelId = GameDbSync.ResolveLevelId(SceneManager.GetActiveScene().name);
            GameDbSync.SyncUpgrades(GameDbSync.ActiveProfileId, levelId, healthLevel, damageLevel, cooldownLevel, besc);
        }
    }

    public void LoadData()
    {
        healthLevel = PlayerPrefs.GetInt("HealthLevel", 0);
        damageLevel = PlayerPrefs.GetInt("DamageLevel", 0);
        cooldownLevel = PlayerPrefs.GetInt("CooldownLevel", 0);
        besc = PlayerPrefs.GetInt("Besc", 0);

        if (GameDbSync.IsReady() && GameDbSync.TryLoadPlayerState(GameDbSync.ActiveProfileId, out var state))
        {
            healthLevel = state.HealthLevel;
            damageLevel = state.DamageLevel;
            cooldownLevel = state.CooldownLevel;
            besc = state.Besc;
        }

        if (healthLevel < 0 || healthLevel > 100) healthLevel = 0;
        if (damageLevel < 0 || damageLevel > 100) damageLevel = 0;
        if (cooldownLevel < 0 || cooldownLevel > 100) cooldownLevel = 0;
    }
}