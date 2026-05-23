using UnityEngine;

/// <summary>
/// 심연 감응 시스템.
/// 증감, 구간 판정, 패시브 배율 제공을 담당한다.
/// </summary>
public class SyncSystem : MonoBehaviour
{
    // ── 구간 판정 ───────────────────────────────────────────────

    public SyncZone GetZone(AllyRuntime unit)
        => GameConstants.GetSyncZone(unit.syncLevel);

    // ── 턴/전투 이벤트 ─────────────────────────────────────────

    public void OnTurnStart(AllyRuntime unit)
    {
        if (unit.syncExplodeTurnsLeft > 0)
        {
            unit.syncExplodeTurnsLeft--;
            if (unit.syncExplodeTurnsLeft == 0)
                unit.syncLevel = GameConstants.SYNC_RESET;
        }

        Gain(unit, GameConstants.SYNC_TURN_GAIN);
    }

    public void OnEnemyDamage(AllyRuntime unit, int damage)
        => Gain(unit, GameConstants.SYNC_DAMAGE_GAIN);

    public void OnKill(AllyRuntime killer)
    {
        Reduce(killer, GameConstants.SYNC_KILL_REDUCE);

        // 연희 공명: 처치 시 게이지 보너스
        if (GetZone(killer) == SyncZone.Resonance)
            killer.skillGauge = Mathf.Min(100, killer.skillGauge + killer.data.syncPassive.resonance.killGaugeBonus);
    }

    public void OnHeal(AllyRuntime healer, AllyRuntime target)
    {
        Reduce(healer, GameConstants.SYNC_HEAL_REDUCE);

        // 이린 공명: 힐 시 대상 감응 감소
        if (GetZone(healer) == SyncZone.Resonance)
        {
            int reduction = healer.data.syncPassive.resonance.healReducesTargetSync;
            if (reduction > 0)
                Reduce(target, reduction);
        }
    }

    public void OnBlockSkill(AllyRuntime unit)
        => Reduce(unit, GameConstants.SYNC_BLOCK_REDUCE);

    // ── 배율 제공 ──────────────────────────────────────────────

    public float GetAtkMult(AllyRuntime unit)
    {
        var zone    = GetZone(unit);
        var passive = unit.data.syncPassive.Get(zone);
        float mult  = passive.selfAtkMult * unit.atkUpBuff;

        // 세온 atkUpMult는 DoBuff에서 이미 적용됨
        return mult;
    }

    public float GetHealMult(AllyRuntime unit)
        => unit.data.syncPassive.Get(GetZone(unit)).selfHealMult;

    public float GetReceivedHealMult(AllyRuntime unit)
        => unit.data.syncPassive.Get(GetZone(unit)).receivedHealMult;

    public float GetShieldMult(AllyRuntime unit)
        => unit.data.syncPassive.Get(GetZone(unit)).shieldMult;

    public float GetAtkUpMult(AllyRuntime unit)
        => unit.data.syncPassive.Get(GetZone(unit)).atkUpMult;

    public float GetAoeMult(AllyRuntime unit)
        => unit.data.syncPassive.Get(GetZone(unit)).aoeDamageMult;

    // ── 내부 헬퍼 ──────────────────────────────────────────────

    private void Gain(AllyRuntime unit, int amount)
    {
        unit.syncLevel = Mathf.Clamp(unit.syncLevel + amount, 0, 100);

        if (unit.syncLevel >= 100)
        {
            unit.syncLevel            = GameConstants.SYNC_RESET;
            unit.syncExplodeTurnsLeft = GameConstants.SYNC_EXPLODE_DURATION;
            Debug.Log($"[심연 감응] {unit.agentName} 폭발! {GameConstants.SYNC_EXPLODE_DURATION}턴 지속");
        }
    }

    private void Reduce(AllyRuntime unit, int amount)
        => unit.syncLevel = Mathf.Max(0, unit.syncLevel - amount);
}
