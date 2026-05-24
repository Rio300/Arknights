using System.Collections.Generic;
using UnityEngine;

public enum SkillTargetType { SingleEnemy, AllEnemies, FrontRowEnemies, AllAllies, LowHpAllies, Self, FanShape }
public enum SkillDamageType { Physical, Magic, Chaos, Heal, Shield, Buff, None }

[CreateAssetMenu(fileName = "New Skill", menuName = "BWN/Skill Data")]
public class SkillData : ScriptableObject
{
    [Header("기본 정보")]
    public int    index;
    public string skillName;
    public List<string> tags = new();

    [Header("효과 설명")]
    public SkillTargetType targetType;
    public SkillDamageType damageType;
    [TextArea] public string targetDesc;
    [TextArea] public string effectDesc;
    [TextArea] public string lore;
    public Sprite effectSprite;

    [Header("수치")]
    [Tooltip("ATK 또는 MATK 배율 (1.0 = 100%)")]
    public float damageMult   = 1f;
    [Tooltip("힐/보호막 배율")]
    public float healMult     = 1f;
    [Tooltip("최대 대상 수 (0 = 전체)")]
    public int   maxTargets   = 0;
    [Tooltip("소아 3연타 여부")]
    public bool  isSoaMultiHit = false;
    [Tooltip("소아 단일 대상 다연타 타격 수 (isSoaMultiHit && SingleEnemy 전용)")]
    public int   hitCount      = 1;
    [Tooltip("방어 무시 여부 (카오스)")]
    public bool  ignoreDefense = false;
}
