using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProfileMenuUI : MonoBehaviour
{
    [Header("UI элементы")]
    public GameObject panel;
    public InputField nameInput;
    public Dropdown profilesDropdown;
    public Text statusText;
    public Button registerOrPlayButton;
    public Button selectExistingButton;
    public Button closeButton;

    private List<PlayerProfileRow> cachedProfiles = new List<PlayerProfileRow>();

    void Start()
    {
        registerOrPlayButton?.onClick.AddListener(OnRegisterOrSelect);
        selectExistingButton?.onClick.AddListener(OnSelectFromDropdown);
        closeButton?.onClick.AddListener(Hide);

        if (panel != null) panel.SetActive(false);
        RefreshProfilesList();
    }

    public void Show()
    {
        RefreshProfilesList();
        if (panel != null) panel.SetActive(true);
    }

    public void Hide()
    {
        if (panel != null) panel.SetActive(false);
    }

    public void RefreshProfilesList()
    {
        cachedProfiles = GameDbSync.GetAllProfiles();
        if (profilesDropdown == null) return;

        profilesDropdown.ClearOptions();
        var options = new List<string>();
        int activeIndex = 0;

        for (int i = 0; i < cachedProfiles.Count; i++)
        {
            var p = cachedProfiles[i];
            options.Add($"{p.player_name} (💎 {p.besc_balance})");
            if (p.profile_id == GameDbSync.ActiveProfileId)
                activeIndex = i;
        }

        if (options.Count == 0)
            options.Add("Нет профилей");

        profilesDropdown.AddOptions(options);
        profilesDropdown.value = Mathf.Clamp(activeIndex, 0, options.Count - 1);
    }

    private void OnRegisterOrSelect()
    {
        string inputName = nameInput != null ? nameInput.text : "";
        if (!GameDbSync.RegisterOrSelectProfile(inputName, out var profile, out string error))
        {
            if (statusText != null) statusText.text = error;
            return;
        }

        ApplyProfileToManagers(profile.profile_id);
        if (statusText != null) statusText.text = $"Активный игрок: {profile.player_name}";
        RefreshProfilesList();
    }

    private void OnSelectFromDropdown()
    {
        if (profilesDropdown == null || cachedProfiles.Count == 0) return;
        int idx = Mathf.Clamp(profilesDropdown.value, 0, cachedProfiles.Count - 1);
        var profile = cachedProfiles[idx];

        GameDbSync.ActiveProfileId = profile.profile_id;
        ApplyProfileToManagers(profile.profile_id);

        if (statusText != null) statusText.text = $"Выбран: {profile.player_name}";
    }

    private void ApplyProfileToManagers(int profileId)
    {
        if (UpgradeManager.Instance != null && GameDbSync.TryLoadPlayerState(profileId, out var state))
        {
            UpgradeManager.Instance.besc = state.Besc;
            UpgradeManager.Instance.healthLevel = state.HealthLevel;
            UpgradeManager.Instance.damageLevel = state.DamageLevel;
            UpgradeManager.Instance.cooldownLevel = state.CooldownLevel;
            UpgradeManager.Instance.SaveData();
            UpgradeManager.Instance.ApplyUpgradesToPlayer();
        }
    }
}