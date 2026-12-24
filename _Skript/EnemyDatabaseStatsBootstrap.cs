using System.Collections.Generic;
using SQLite;
using UnityEngine;

/// <summary>
/// Applies enemy balance values from game_db.db without changing player stats,
/// player upgrades, enemy AI routines, or Besc drop settings.
/// </summary>
public sealed class EnemyDatabaseStatsBootstrap : MonoBehaviour
{
    [Table("enemies")]
    private class EnemyRow
    {
        [Column("code")] public string Code { get; set; }
        [Column("base_hp")] public int BaseHp { get; set; }
        [Column("base_damage")] public int BaseDamage { get; set; }
        [Column("speed")] public float Speed { get; set; }
        [Column("detection_range")] public float DetectionRange { get; set; }
    }

    [Table("boss_phases")]
    private class BossPhaseRow
    {
        [Column("phase_id")] public int PhaseId { get; set; }
        [Column("phase_number")] public int PhaseNumber { get; set; }
        [Column("hp_threshold")] public float HpThreshold { get; set; }
    }

    [Table("enemy_attacks")]
    private class BossAttackRow
    {
        [Column("phase_id")] public int PhaseId { get; set; }
        [Column("name")] public string Name { get; set; }
        [Column("damage")] public int Damage { get; set; }
        [Column("cooldown")] public float Cooldown { get; set; }
    }

    private readonly HashSet<int> appliedInstances = new HashSet<int>();
    private Dictionary<string, EnemyRow> enemyRows;
    private Dictionary<int, BossPhaseRow> bossPhases;
    private List<BossAttackRow> bossAttacks;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateRunner()
    {
        var runnerObject = new GameObject("EnemyDatabaseStatsBootstrap");
        DontDestroyOnLoad(runnerObject);
        runnerObject.AddComponent<EnemyDatabaseStatsBootstrap>();
    }

    private void Start()
    {
        LoadRows();
        ApplyToLoadedEnemies();
    }

    private void Update()
    {
        // Also catches enemies instantiated later during gameplay.
        if (enemyRows == null)
            LoadRows();

        if (enemyRows != null)
            ApplyToLoadedEnemies();
    }

    private void LoadRows()
    {
        if (!GameDbSync.IsReady())
            return;

        var db = DatabaseManager.Instance.Connection;
        var rows = db.Table<EnemyRow>().ToList();
        enemyRows = new Dictionary<string, EnemyRow>();

        foreach (var row in rows)
            enemyRows[row.Code] = row;

        var phaseRows = db.Query<BossPhaseRow>(
            "SELECT phase_id, phase_number, hp_threshold FROM boss_phases " +
            "WHERE enemy_id = (SELECT enemy_id FROM enemies WHERE code = ?)", "kaishern");

        bossPhases = new Dictionary<int, BossPhaseRow>();
        foreach (var phase in phaseRows)
            bossPhases[phase.PhaseNumber] = phase;

        bossAttacks = db.Query<BossAttackRow>(
            "SELECT bp.phase_id, ea.name, ea.damage, ea.cooldown " +
            "FROM enemy_attacks ea INNER JOIN boss_phases bp ON bp.phase_id = ea.phase_id " +
            "WHERE bp.enemy_id = (SELECT enemy_id FROM enemies WHERE code = ?)", "kaishern");

        Debug.Log($"[Enemy DB] Загружено типов врагов: {enemyRows.Count}; атак босса: {bossAttacks.Count}");
    }

    private void ApplyToLoadedEnemies()
    {
        ApplyBrawlers();
        ApplySuicides();
        ApplyScalpels();
        ApplyWhisperers();
        ApplyBosses();
    }

    private bool TryGet(string code, int instanceId, out EnemyRow row)
    {
        row = null;
        if (appliedInstances.Contains(instanceId) || enemyRows == null)
            return false;

        if (!enemyRows.TryGetValue(code, out row))
            return false;

        appliedInstances.Add(instanceId);
        return true;
    }

    private void ApplyHealth(GameObject target, int baseHp)
    {
        // Health is shared with the player. Only objects identified as enemies
        // by their enemy AI component are passed here.
        var health = target.GetComponent<Health>();
        if (health == null)
            return;

        health.maxHealth = baseHp;
        health.currentHealth = baseHp;
    }

    private void ApplyBrawlers()
    {
        foreach (var enemy in FindObjectsOfType<EnemyBrawler>())
        {
            if (!TryGet("brawler", enemy.GetInstanceID(), out var row)) continue;
            enemy.detectionRange = row.DetectionRange;
            enemy.damage = row.BaseDamage;
            enemy.patrolSpeed = row.Speed;
            ApplyHealth(enemy.gameObject, row.BaseHp);
        }
    }

    private void ApplySuicides()
    {
        foreach (var enemy in FindObjectsOfType<EnemySuicide>())
        {
            if (!TryGet("suicide", enemy.GetInstanceID(), out var row)) continue;
            enemy.detectionRange = row.DetectionRange;
            enemy.chaseSpeed = row.Speed;
            enemy.explosionDamage = row.BaseDamage;
            ApplyHealth(enemy.gameObject, row.BaseHp);
        }
    }

    private void ApplyScalpels()
    {
        foreach (var enemy in FindObjectsOfType<EnemyScalpel>())
        {
            if (!TryGet("scalpel", enemy.GetInstanceID(), out var row)) continue;
            enemy.detectionRange = row.DetectionRange;
            enemy.jumpDamage = row.BaseDamage;
            enemy.groundCombatSpeed = row.Speed;
            ApplyHealth(enemy.gameObject, row.BaseHp);
        }
    }

    private void ApplyWhisperers()
    {
        foreach (var enemy in FindObjectsOfType<EnemyWhisperer>())
        {
            if (!TryGet("whisperer", enemy.GetInstanceID(), out var row)) continue;
            enemy.agroRange = row.DetectionRange;
            enemy.moveSpeed = row.Speed;
            ApplyHealth(enemy.gameObject, row.BaseHp);
        }
    }

    private void ApplyBosses()
    {
        foreach (var boss in FindObjectsOfType<BossKaishern>())
        {
            if (!TryGet("kaishern", boss.GetInstanceID(), out var row)) continue;

            boss.maxHealth = row.BaseHp;
            boss.moveSpeed = row.Speed;

            if (bossPhases != null)
            {
                if (bossPhases.TryGetValue(2, out var phase2))
                    boss.phase2Threshold = phase2.HpThreshold;
                if (bossPhases.TryGetValue(3, out var phase3))
                    boss.phase3Threshold = phase3.HpThreshold;
            }

            ApplyBossAttackValues(boss);
            Debug.Log($"[Enemy DB] Кайшерн: HP {boss.maxHealth}, скорость {boss.moveSpeed}");
        }
    }

    private void ApplyBossAttackValues(BossKaishern boss)
    {
        if (bossAttacks == null || bossPhases == null)
            return;

        foreach (var attack in bossAttacks)
        {
            var phaseNumber = 0;
            foreach (var phase in bossPhases.Values)
            {
                if (phase.PhaseId == attack.PhaseId)
                {
                    phaseNumber = phase.PhaseNumber;
                    break;
                }
            }

            // Match the database attack names; preserve all other boss behavior.
            switch (attack.Name)
            {
                case "Удар по земле":
                    boss.slamDamage = attack.Damage;
                    boss.slamCooldown = attack.Cooldown;
                    break;
                case "Залп кристаллов":
                    boss.barrageDamage = attack.Damage;
                    boss.barrageCooldown = attack.Cooldown;
                    break;
                case "Кристальный шторм":
                    boss.stormDamage = attack.Damage;
                    boss.stormCooldown = attack.Cooldown;
                    break;
                case "Казнь":
                    boss.executionDamage = attack.Damage;
                    boss.executionCooldown = attack.Cooldown;
                    break;
            }
        }
    }
}
