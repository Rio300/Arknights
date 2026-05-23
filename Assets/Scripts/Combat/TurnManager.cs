using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 라인 디펜스 턴 진행 관리자.
/// SyncSystem, LaneDefenseManager와 협력해 동작한다.
/// </summary>
public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance { get; private set; }

    [Header("참조")]
    public SyncSystem         syncSystem;
    public LaneDefenseManager laneManager;

    [Header("설정")]
    public float autoTurnDelay = 0.8f; // AUTO ON 시 턴 간격(초)

    // 이벤트
    public UnityEvent<AgentRuntime> OnTurnStart  = new();
    public UnityEvent<AgentRuntime> OnTurnEnd    = new();
    public UnityEvent<string>       OnLogMessage = new();
    public UnityEvent               OnBattleEnd  = new();

    // 상태
    public bool   AutoMode    { get; private set; } = false;
    public bool   IsPaused    { get; private set; } = false;
    public int    CurrentRound { get; private set; } = 0;
    public bool   BattleOver  { get; private set; } = false;

    private List<AgentRuntime>  _turnOrder   = new();
    private int                 _turnIdx     = 0;
    private Coroutine           _autoCoroutine;

    // ── 초기화 ─────────────────────────────────────────────────

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void StartBattle(List<AllyRuntime> allies, List<EnemyRuntime> enemies)
    {
        BattleOver    = false;
        CurrentRound  = 1;
        _turnIdx      = 0;
        _turnOrder    = BuildTurnOrder(allies.Cast<AgentRuntime>().ToList(), enemies.Cast<AgentRuntime>().ToList());

        foreach (var unit in allies)
        {
            unit.syncLevel           = GameConstants.SYNC_START;
            unit.syncExplodeTurnsLeft = 0;
        }

        Log($"── 라운드 {CurrentRound} 시작 ──");
        AdvanceTurn();
    }

    // ── 턴 진행 ────────────────────────────────────────────────

    public void AdvanceTurn()
    {
        if (BattleOver || IsPaused) return;

        // 살아있는 유닛만 추려서 순서 재계산
        _turnOrder = _turnOrder.Where(u => u.IsAlive).ToList();
        if (_turnOrder.Count == 0) { EndBattle(false); return; }

        if (_turnIdx >= _turnOrder.Count) _turnIdx = 0;

        var actor = _turnOrder[_turnIdx];
        _turnIdx++;

        // 심연 감응 턴 시작 처리 (아군만)
        if (actor is AllyRuntime ally)
            syncSystem.OnTurnStart(ally);

        OnTurnStart.Invoke(actor);

        if (AutoMode || actor is EnemyRuntime)
            StartCoroutine(ExecuteTurnAuto(actor));
        // else: 수동 입력 대기 — UI가 액션 버튼을 활성화
    }

    // 수동 입력으로 액션 실행 (ActionBar 버튼에서 호출)
    public void ExecuteManualAction(AgentRuntime actor, ActionType action)
    {
        if (AutoMode) return;
        StartCoroutine(ExecuteAction(actor, action, () => FinishTurn(actor)));
    }

    private IEnumerator ExecuteTurnAuto(AgentRuntime actor)
    {
        yield return new WaitForSeconds(autoTurnDelay * (IsPaused ? 999f : 1f));
        ActionType action = ChooseAutoAction(actor);
        yield return ExecuteAction(actor, action, () => FinishTurn(actor));
    }

    private void FinishTurn(AgentRuntime actor)
    {
        OnTurnEnd.Invoke(actor);
        TickCooldowns(actor);
        CheckRoundEnd();
        AdvanceTurn();
    }

    // ── 액션 실행 ──────────────────────────────────────────────

    private IEnumerator ExecuteAction(AgentRuntime actor, ActionType action, System.Action onDone)
    {
        if (actor is AllyRuntime ally)
        {
            switch (action)
            {
                case ActionType.Basic:  ExecuteBasicAttack(ally);  break;
                case ActionType.Skill1: ExecuteSkill(ally, 1);     break;
                case ActionType.Ult:    ExecuteSkill(ally, 2);     break;
            }
        }
        else if (actor is EnemyRuntime enemy)
        {
            ExecuteEnemyAttack(enemy);
        }

        yield return new WaitForSeconds(0.3f);
        onDone?.Invoke();
    }

    // ── 기본 공격 ──────────────────────────────────────────────

    private void ExecuteBasicAttack(AllyRuntime caster)
    {
        var target = FindEnemyTarget();
        if (target == null) return;

        float syncMult = syncSystem.GetAtkMult(caster);
        int   dmg      = CalcPhysical(caster.str, target.defense, syncMult);

        // 소아 3연타 판정
        if (caster.data.basicHits >= 2)
        {
            for (int i = 0; i < caster.data.basicHits; i++)
            {
                var   zone   = syncSystem.GetZone(caster);
                var   zPassive = caster.syncPassive.Get(zone);
                float roll   = Random.value;
                float miss   = 0.50f + caster.syncPassive.cold.soaMissDelta;
                float crit   = 1f    - caster.syncPassive.cold.soaCritDelta;
                float mult   = roll < miss ? 0f : roll >= crit ? 1.5f : 1f;
                if (i == 0 && zone == SyncZone.Resonance
                           && caster.syncPassive.resonance.soaFirstHitGuaranteed)

                    mult = Mathf.Max(mult, 1f);
                target.TakeDamage(Mathf.RoundToInt(dmg * mult));
                Log($"{caster.agentName} 기본공격 {i+1}타: {Mathf.RoundToInt(dmg * mult)}");
            }
        }
        else
        {
            target.TakeDamage(dmg);
            Log($"{caster.agentName} 기본공격: {dmg}");
        }

        caster.skillGauge = Mathf.Min(100, caster.skillGauge + GameConstants.GAUGE_ON_BASIC);

        if (!target.IsAlive)
        {
            syncSystem.OnKill(caster);
            Log($"{target.enemyName} 처치");
            CheckVictory();
        }
    }

    // ── 스킬 실행 ──────────────────────────────────────────────

    private void ExecuteSkill(AllyRuntime caster, int tier) // tier: 1=skill1, 2=ult
    {
        SkillData skill = tier == 2 ? caster.skillUltData : caster.skill1Data;
        if (skill == null) return;

        float syncMult = syncSystem.GetAtkMult(caster);

        switch (skill.damageType)
        {
            case SkillDamageType.Physical:
            case SkillDamageType.Magic:
            case SkillDamageType.Chaos:
                DealSkillDamage(caster, skill, syncMult);
                break;
            case SkillDamageType.Heal:
                DoHeal(caster, skill, syncMult);
                break;
            case SkillDamageType.Shield:
                DoShield(caster, skill);
                break;
            case SkillDamageType.Buff:
                DoBuff(caster, skill);
                break;
        }

        int gainedGauge = tier == 2 ? 0 : GameConstants.GAUGE_ON_SKILL1;
        caster.skillGauge = Mathf.Min(100, caster.skillGauge + gainedGauge);

        // 쿨타임 설정
        if (tier == 1) caster.skill1CdLeft = caster.data.skill1Cd;

        Log($"{caster.agentName} {skill.skillName} 사용");
    }

    private void DealSkillDamage(AllyRuntime caster, SkillData skill, float syncMult)
    {
        int rawAtk = skill.damageType == SkillDamageType.Magic ? caster.intelligence : caster.str;
        var targets = GetSkillTargets(skill);
        foreach (var t in targets)
        {
            int dmg = skill.ignoreDefense
                ? Mathf.RoundToInt(rawAtk * skill.damageMult * syncMult)
                : CalcPhysical(rawAtk, t.defense, syncMult * skill.damageMult);
            t.TakeDamage(dmg);
            if (!t.IsAlive) { syncSystem.OnKill(caster); CheckVictory(); }
        }
    }

    private void DoHeal(AllyRuntime caster, SkillData skill, float syncMult)
    {
        float healSyncMult = syncSystem.GetHealMult(caster);
        if (caster.syncPassive.explode.cannotHealAllies &&
            syncSystem.GetZone(caster) == SyncZone.Explode) return;

        var targets = GetHealTargets(skill);
        foreach (var t in targets)
        {
            float recvMult = t is AllyRuntime a ? syncSystem.GetReceivedHealMult(a) : 1f;
            int   amount   = Mathf.RoundToInt(caster.intelligence * skill.healMult * healSyncMult * recvMult);
            t.Heal(amount);
            if (t is AllyRuntime ta)
                syncSystem.OnHeal(caster, ta);
        }
    }

    private void DoShield(AllyRuntime caster, SkillData skill)
    {
        float shieldMult = syncSystem.GetShieldMult(caster);
        var   targets    = GetHealTargets(skill);
        foreach (var t in targets)
        {
            int amount = Mathf.RoundToInt((caster.str + caster.data.defense) * 10 * skill.healMult * shieldMult);
            t.AddShield(amount);
        }
    }

    private void DoBuff(AllyRuntime caster, SkillData skill)
    {
        float buffMult = syncSystem.GetAtkUpMult(caster);
        foreach (var ally in GetAllAllies())
            ally.atkUpBuff = buffMult;
        Log($"ATK UP x{buffMult:F2} 부여");
    }

    // ── 적 AI ──────────────────────────────────────────────────

    private void ExecuteEnemyAttack(EnemyRuntime enemy)
    {
        var targets = GetAllAllies();
        if (targets.Count == 0) return;

        // 75% 전열 우선 타깃
        AllyRuntime target;
        var front = targets.Where(a => a.row == "front").ToList();
        if (front.Count > 0 && Random.value < GameConstants.ENEMY_FRONT_TARGET_CHANCE)
            target = front[Random.Range(0, front.Count)];
        else
            target = targets[Random.Range(0, targets.Count)];

        int dmg = CalcPhysical(enemy.str, target.data.defense, 1f);
        target.TakeDamage(dmg);
        syncSystem.OnEnemyDamage(target, dmg);
        Log($"{enemy.enemyName} → {target.agentName} {dmg} 피해");

        if (!target.IsAlive)
            Log($"{target.agentName} 전투 불능");
    }

    // ── 유틸 ───────────────────────────────────────────────────

    private int CalcPhysical(int atk, int def, float mult)
    {
        float reduction = def / (float)(def + GameConstants.DEF_COEFF);
        return Mathf.Max(1, Mathf.RoundToInt(atk * mult * (1f - reduction)));
    }

    private ActionType ChooseAutoAction(AgentRuntime actor)
    {
        if (actor is not AllyRuntime ally) return ActionType.Basic;
        if (ally.skillGauge >= 100) return ActionType.Ult;
        if (ally.skill1CdLeft <= 0)  return ActionType.Skill1;
        return ActionType.Basic;
    }

    private void TickCooldowns(AgentRuntime actor)
    {
        if (actor is AllyRuntime a && a.skill1CdLeft > 0)
            a.skill1CdLeft--;
    }

    private void CheckRoundEnd()
    {
        // 라운드 종료 판단은 LaneDefenseManager가 담당
        laneManager?.OnTurnComplete();
    }

    private void CheckVictory()
    {
        if (laneManager != null && laneManager.CheckVictory())
            EndBattle(true);
    }

    private void EndBattle(bool victory)
    {
        BattleOver = true;
        Log(victory ? "── 방어 성공 ──" : "── 방어 실패 ──");
        OnBattleEnd.Invoke();
    }

    // ── 타깃 선택 ──────────────────────────────────────────────

    private EnemyRuntime FindEnemyTarget()
        => laneManager?.GetFrontEnemy();

    private List<EnemyRuntime> GetSkillTargets(SkillData skill)
        => laneManager?.GetEnemyTargets(skill.targetType) ?? new();

    private List<AllyRuntime> GetHealTargets(SkillData skill)
    {
        var all = GetAllAllies();
        if (skill.maxTargets > 0)
            return all.OrderBy(a => a.HpRatio).Take(skill.maxTargets).ToList();
        return all;
    }

    private List<AllyRuntime> GetAllAllies()
        => laneManager?.GetActiveAllies() ?? new();

    private List<AgentRuntime> BuildTurnOrder(List<AgentRuntime> a, List<AgentRuntime> b)
    {
        var all = new List<AgentRuntime>(a);
        all.AddRange(b);
        // speed 기준 정렬 (동률이면 랜덤)
        return all.OrderByDescending(u => u.speed)
                  .ThenBy(_ => Random.value)
                  .ToList();
    }

    // ── AUTO 토글 ──────────────────────────────────────────────

    public void SetAutoMode(bool on)
    {
        AutoMode = on;
        Log($"AUTO {(on ? "ON" : "OFF")}");
    }

    public void SetPause(bool pause) => IsPaused = pause;

    private void Log(string msg) => OnLogMessage.Invoke(msg);
}

public enum ActionType { Basic, Skill1, Ult }
