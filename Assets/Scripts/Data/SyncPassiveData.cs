using System;
using UnityEngine;

[Serializable]
public class SyncZonePassive
{
    [Tooltip("자신 공격력 배율 (1.0 = 기본)")]
    public float selfAtkMult      = 1f;
    [Tooltip("팀 공격력 배율")]
    public float teamAtkMult      = 1f;
    [Tooltip("받는 힐 배율")]
    public float receivedHealMult = 1f;
    [Tooltip("자신 힐 배율")]
    public float selfHealMult     = 1f;
    [Tooltip("자신 마법 피해 배율")]
    public float selfMagicDmgMult = 1f;
    [Tooltip("보호막 배율")]
    public float shieldMult       = 1f;
    [Tooltip("광역 피해 배율")]
    public float aoeDamageMult    = 1f;
    [Tooltip("강화 버프 배율 (세온)")]
    public float atkUpMult        = 1f;
    [Tooltip("힐 시 대상 감응 감소량")]
    public int   healReducesTargetSync = 0;
    [Tooltip("적 처치 시 게이지 보너스")]
    public int   killGaugeBonus   = 0;
    [Tooltip("힐 불가 여부 (이린 폭발)")]
    public bool  cannotHealAllies = false;

    // 소아 전용
    [Tooltip("소아: 빗나감 확률 보정")]
    public float soaMissDelta  = 0f;
    [Tooltip("소아: 약점 확률 보정")]
    public float soaCritDelta  = 0f;
    [Tooltip("소아: 첫 타 확정 명중")]
    public bool  soaFirstHitGuaranteed = false;
    [Tooltip("소아: 강제 빗나감 확률")]
    public float soaMissForce  = 0f;
    [Tooltip("소아: 강제 약점 확률")]
    public float soaCritForce  = 0f;
}

[Serializable]
public class SyncPassiveData
{
    public SyncZonePassive cold      = new SyncZonePassive();
    public SyncZonePassive resonance = new SyncZonePassive();
    public SyncZonePassive explode   = new SyncZonePassive();

    public SyncZonePassive Get(SyncZone zone)
    {
        return zone switch
        {
            SyncZone.Cold      => cold,
            SyncZone.Resonance => resonance,
            SyncZone.Explode   => explode,
            _                  => resonance,
        };
    }
}
