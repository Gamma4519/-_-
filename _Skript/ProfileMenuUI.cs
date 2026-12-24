using System;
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
    private Action authenticatedCallback;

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
        authenticatedCallback = null;
        RefreshProfilesList();
        if (panel != null) panel.SetActive(true);
    }

    // Used by MainMenu: the game starts only after successful login/registration.
    public void ShowForLogin(Action onAuthenticated)
    {
        authenticatedCallback = onAuthenticated;
        RefreshProfilesList();
        if (panel != null) panel.SetActive(true);
        if (statusText != null)
            statusText.text = "Введите имя нового игрока или выберите существующий профиль.";
    }

    public void Hide()
    {
        if (panel != null) panel.SetActive(false);
        authenticatedCallback = null;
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
            options.Add($"{p.player_name} (БЕСК: {p.besc_balance})");
            if (p.profile_id == GameDbSync.ActiveProfileId)
                activeIndex = i;
        }

        if (options.Count == 0)
            options.Add("Пока нет сохранённых профилей");

        profilesDropdown.AddOptions(options);
        profilesDropdown.value = Mathf.Clamp(activeIndex, 0, options.Count - 1);
    }

    private void OnRegisterOrSelect()
    {
        string inputName = nameInput != null ? nameInput.text : string.Empty;
        if (!GameDbSync.RegisterOrSelectProfile(inputName, out var profile, out string error))
        {
            if (statusText != null) statusText.text = error;
            return;
        }

        CompleteAuthentication(profile);
    }

    private void OnSelectFromDropdown()
    {
        if (profilesDropdown == null || cachedProfiles.Count == 0)
        {
            if (statusText != null) statusText.text = "Сначала создайте профиль или выберите существующий.";
            return;
        }

        int idx = Mathf.Clamp(profilesDropdown.value, 0, cachedProfiles.Count - 1);
        var profile = cachedProfiles[idx];

        GameDbSync.ActiveProfileId = profile.profile_id;
        CompleteAuthentication(profile);
    }

    private void CompleteAuthentication(PlayerProfileRow profile)
    {
        ApplyProfileToManagers(profile.profile_id);
        RefreshProfilesList();

        if (statusText != null)
            statusText.text = $"Вход выполнен: {profile.player_name}";

        Action callback = authenticatedCallback;
        authenticatedCallback = null;

        if (callback != null)
        {
            if (panel != null) panel.SetActive(false);
            callback.Invoke();
        }
    }

    private void ApplyProfileToManagers(int profileId)
    {
        if (UpgradeManager.Instance != null &&
            GameDbSync.TryLoadPlayerState(profileId, out var state))
        {
            // Restore the selected profile's existing currency and upgrades.
            UpgradeManager.Instance.besc = state.Besc;
            UpgradeManager.Instance.healthLevel = state.HealthLevel;
            UpgradeManager.Instance.damageLevel = state.DamageLevel;
            UpgradeManager.Instance.cooldownLevel = state.CooldownLevel;
            UpgradeManager.Instance.SaveData();
            UpgradeManager.Instance.ApplyUpgradesToPlayer();
        }
    }
}