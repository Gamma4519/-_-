using System;
using System.Collections.Generic;
using System.Linq;
using SQLite;
using UnityEngine;

[Table("player_profiles")]
public class PlayerProfileRow
{
    [PrimaryKey, AutoIncrement]
    [Column("profile_id")]
    public int profile_id { get; set; }

    [Column("player_name")]
    public string player_name { get; set; }

    [Column("besc_balance")]
    public int besc_balance { get; set; }

    [Column("created_at")]
    public string created_at { get; set; }
}

[Table("levels")]
public class LevelRow
{
    [PrimaryKey, AutoIncrement]
    [Column("level_id")]
    public int level_id { get; set; }

    [Column("scene_name")]
    public string scene_name { get; set; }

    [Column("title")]
    public string title { get; set; }

    [Column("sort_order")]
    public int sort_order { get; set; }
}

[Table("saves")]
public class SaveTableRow
{
    [PrimaryKey, AutoIncrement]
    [Column("save_id")]
    public int save_id { get; set; }

    [Column("profile_id")]
    public int profile_id { get; set; }

    [Column("level_id")]
    public int level_id { get; set; }

    [Column("checkpoint_id")]
    public int? checkpoint_id { get; set; }

    [Column("saved_at")]
    public string saved_at { get; set; }
}

[Table("save_upgrades")]
public class SaveUpgradeRow
{
    [PrimaryKey, AutoIncrement]
    [Column("save_upgrade_id")]
    public int save_upgrade_id { get; set; }

    [Column("save_id")]
    public int save_id { get; set; }

    [Column("upgrade_type_id")]
    public int upgrade_type_id { get; set; }

    [Column("current_level")]
    public int current_level { get; set; }
}

public struct PlayerDbState
{
    public int ProfileId;
    public string PlayerName;
    public int Besc;
    public int HealthLevel;
    public int DamageLevel;
    public int CooldownLevel;
    public int? CheckpointId;
    public int LevelId;
}

public static class GameDbSync
{
    private const int UpgradeHealthId = 1;
    private const int UpgradeDamageId = 2;
    private const int UpgradeCooldownId = 3;

    public static int ActiveProfileId
    {
        get => PlayerPrefs.GetInt("ActiveProfileId", 1);
        set
        {
            PlayerPrefs.SetInt("ActiveProfileId", value);
            PlayerPrefs.Save();
        }
    }

    public static bool IsReady()
    {
        return DatabaseManager.Instance != null && DatabaseManager.Instance.Connection != null;
    }

    public static int ResolveLevelId(string sceneName)
    {
        if (!IsReady()) return 1;
        var db = DatabaseManager.Instance.Connection;
        var level = db.Table<LevelRow>().FirstOrDefault(l => l.scene_name == sceneName);
        if (level != null) return level.level_id;

        return sceneName switch
        {
            "Level1_Metro" => 1,
            "Level2_Catacombs" => 2,
            _ => 1
        };
    }

    public static List<PlayerProfileRow> GetAllProfiles()
    {
        if (!IsReady()) return new List<PlayerProfileRow>();
        return DatabaseManager.Instance.Connection
            .Table<PlayerProfileRow>()
            .OrderBy(p => p.profile_id)
            .ToList();
    }

    public static PlayerProfileRow EnsureProfile(int profileId = 1, string defaultName = "Игрок")
    {
        if (!IsReady()) return null;
        var db = DatabaseManager.Instance.Connection;

        var profile = db.Table<PlayerProfileRow>().FirstOrDefault(p => p.profile_id == profileId);
        if (profile != null) return profile;

        var created = new PlayerProfileRow
        {
            player_name = $"{defaultName}_{profileId}",
            besc_balance = 0,
            created_at = DateTime.UtcNow.ToString("o")
        };
        db.Insert(created);
        return created;
    }

    public static bool RegisterOrSelectProfile(string rawName, out PlayerProfileRow profile, out string error)
    {
        profile = null;
        error = null;

        if (!IsReady())
        {
            error = "База данных не подключена.";
            return false;
        }

        string name = (rawName ?? "").Trim();
        if (name.Length < 2)
        {
            error = "Имя должно быть не короче 2 символов.";
            return false;
        }

        var db = DatabaseManager.Instance.Connection;
        var existing = db.Table<PlayerProfileRow>().FirstOrDefault(p => p.player_name == name);

        if (existing != null)
        {
            profile = existing;
            ActiveProfileId = existing.profile_id;
            return true;
        }

        var created = new PlayerProfileRow
        {
            player_name = name,
            besc_balance = 0,
            created_at = DateTime.UtcNow.ToString("o")
        };
        db.Insert(created);

        int levelId = ResolveLevelId("Level1_Metro");
        int saveId = EnsureSaveAndGetId(created.profile_id, levelId, null);
        if (saveId > 0)
        {
            UpsertUpgrade(db, saveId, UpgradeHealthId, 0);
            UpsertUpgrade(db, saveId, UpgradeDamageId, 0);
            UpsertUpgrade(db, saveId, UpgradeCooldownId, 0);
        }

        profile = created;
        ActiveProfileId = created.profile_id;
        return true;
    }

    public static int EnsureSaveAndGetId(int profileId, int levelId, int? checkpointId)
    {
        if (!IsReady()) return -1;
        var db = DatabaseManager.Instance.Connection;

        EnsureProfile(profileId);
        string now = DateTime.UtcNow.ToString("o");
        var existing = db.Table<SaveTableRow>().FirstOrDefault(s => s.profile_id == profileId);

        if (existing == null)
        {
            var row = new SaveTableRow
            {
                profile_id = profileId,
                level_id = levelId,
                checkpoint_id = checkpointId,
                saved_at = now
            };
            db.Insert(row);
            return row.save_id;
        }

        existing.level_id = levelId;
        if (checkpointId.HasValue)
            existing.checkpoint_id = checkpointId.Value;
        existing.saved_at = now;
        db.Update(existing);
        return existing.save_id;
    }

    public static void SaveProgress(int profileId, int levelId, int? checkpointId)
    {
        EnsureSaveAndGetId(profileId, levelId, checkpointId);
    }

    public static void SyncUpgrades(int profileId, int levelId, int healthLvl, int damageLvl, int cooldownLvl, int besc)
    {
        if (!IsReady()) return;
        var db = DatabaseManager.Instance.Connection;

        var profile = EnsureProfile(profileId);
        if (profile != null)
        {
            profile.besc_balance = besc;
            db.Update(profile);
        }

        int saveId = EnsureSaveAndGetId(profileId, levelId, null);
        if (saveId <= 0) return;

        UpsertUpgrade(db, saveId, UpgradeHealthId, healthLvl);
        UpsertUpgrade(db, saveId, UpgradeDamageId, damageLvl);
        UpsertUpgrade(db, saveId, UpgradeCooldownId, cooldownLvl);

        PlayerPrefs.SetInt("Besc", besc);
        PlayerPrefs.Save();
    }

    public static void RecordPurchase(int profileId, int levelId, int assortmentId, int unitPrice, int quantity = 1)
    {
        if (!IsReady()) return;
        var db = DatabaseManager.Instance.Connection;

        int saveId = EnsureSaveAndGetId(profileId, levelId, null);
        if (saveId <= 0) return;

        db.Execute(
            @"INSERT INTO purchases (save_id, assortment_id, quantity, unit_price, purchased_at)
              VALUES (?, ?, ?, ?, ?);",
            saveId, assortmentId, quantity, unitPrice, DateTime.UtcNow.ToString("o"));
    }

    public static bool TryLoadPlayerState(int profileId, out PlayerDbState state)
    {
        state = default;
        if (!IsReady()) return false;
        var db = DatabaseManager.Instance.Connection;

        var profile = db.Table<PlayerProfileRow>().FirstOrDefault(p => p.profile_id == profileId);
        if (profile == null) return false;

        var save = db.Table<SaveTableRow>().FirstOrDefault(s => s.profile_id == profileId);
        int saveId = save != null ? save.save_id : -1;

        int healthLvl = 0, damageLvl = 0, cooldownLvl = 0;
        if (saveId > 0)
        {
            foreach (var row in db.Table<SaveUpgradeRow>().Where(u => u.save_id == saveId))
            {
                if (row.upgrade_type_id == UpgradeHealthId) healthLvl = row.current_level;
                else if (row.upgrade_type_id == UpgradeDamageId) damageLvl = row.current_level;
                else if (row.upgrade_type_id == UpgradeCooldownId) cooldownLvl = row.current_level;
            }
        }

        state = new PlayerDbState
        {
            ProfileId = profile.profile_id,
            PlayerName = profile.player_name,
            Besc = profile.besc_balance,
            HealthLevel = healthLvl,
            DamageLevel = damageLvl,
            CooldownLevel = cooldownLvl,
            CheckpointId = save?.checkpoint_id,
            LevelId = save?.level_id ?? 1
        };
        return true;
    }

    public static void UpsertUpgrade(SQLiteConnection db, int saveId, int upgradeTypeId, int currentLevel)
    {
        db.Execute(
            @"INSERT INTO save_upgrades (save_id, upgrade_type_id, current_level)
              VALUES (?, ?, ?)
              ON CONFLICT(save_id, upgrade_type_id) DO UPDATE SET current_level = excluded.current_level;",
            saveId, upgradeTypeId, currentLevel);
    }
}