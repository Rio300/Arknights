using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

public static class SkillDataImporter
{
    private const string OUTPUT_PATH = "Assets/Data/Skills";

    [MenuItem("BWN/Import/전체 스킬 데이터 생성")]
    public static void ImportAll()
    {
        if (!Directory.Exists(Application.dataPath + "/Data/Skills"))
            Directory.CreateDirectory(Application.dataPath + "/Data/Skills");

        // ── 공용/레거시 스킬 ───────────────────────────────────
        Make(1,  "정밀 저격",    new[]{"단일","물리","원거리"}, SkillTargetType.SingleEnemy, SkillDamageType.Physical,  "HP 가장 높은 적 1체", "ATK 240% 물리 피해", damageMult:2.4f);
        Make(2,  "로직 월",      new[]{"지원","보호막","아군 전체"}, SkillTargetType.AllAllies,  SkillDamageType.Shield,   "생존 모든 아군", "HP·DEF 비례 보호막 부여", healMult:1f);
        Make(3,  "복원 신호",    new[]{"회복","지원","후방"}, SkillTargetType.LowHpAllies, SkillDamageType.Heal,    "HP 낮은 아군 최대 3명", "MATK 비례 HP 회복", healMult:1.5f, maxTargets:3);
        Make(4,  "전술 강화",    new[]{"버프","공격 강화","아군 전체"}, SkillTargetType.AllAllies,  SkillDamageType.Buff,    "생존 모든 아군", "다음 행동 시 공격력 증가");
        Make(5,  "블레이드 러시",new[]{"단일","돌진","처형"}, SkillTargetType.SingleEnemy, SkillDamageType.Physical,  "HP 가장 낮은 적 1체", "ATK 210% 물리 피해", damageMult:2.1f);
        Make(6,  "열압 폭발",    new[]{"광역","마법","폭발"}, SkillTargetType.AllEnemies,  SkillDamageType.Magic,    "적 전체", "MATK 기반 마법 피해", damageMult:1.6f);
        Make(7,  "임기응변",     new[]{"단일","카오스","자가 강화"}, SkillTargetType.SingleEnemy, SkillDamageType.Chaos,    "적 1체", "방어 무시 카오스 피해", damageMult:1.8f, ignoreDefense:true);
        Make(8,  "백야",         new[]{"광역","마법","회복"}, SkillTargetType.AllEnemies,  SkillDamageType.Magic,    "모든 적·아군", "적 마법 피해 + 아군 회복", damageMult:1.5f, healMult:1.2f);
        Make(9,  "기억 절단",    new[]{"단일","물리","절단"}, SkillTargetType.SingleEnemy, SkillDamageType.Physical,  "적 1체", "ATK 230% 물리 + 자신 보호막", damageMult:2.3f);
        Make(10, "잔향 표식",    new[]{"단일","마법","분석"}, SkillTargetType.SingleEnemy, SkillDamageType.Magic,    "적 1체", "MATK 170% 마법 + 다음 아군 강화", damageMult:1.7f);
        Make(11, "감정 방벽",    new[]{"지원","보호막","아군 전체"}, SkillTargetType.AllAllies,  SkillDamageType.Shield,   "생존 모든 아군", "HP·저항 비례 보호막", healMult:1f);
        Make(12, "백야 관측",    new[]{"광역","마법","관측"}, SkillTargetType.AllEnemies,  SkillDamageType.Magic,    "적 전체", "MATK 기반 마법 피해", damageMult:1.7f);
        Make(13, "현장 재구축",  new[]{"회복","보호막","복구"}, SkillTargetType.LowHpAllies, SkillDamageType.Heal,    "HP 낮은 아군 최대 2명", "MATK 비례 HP 회복 + 보호막", healMult:1.4f, maxTargets:2);
        Make(14, "경계 노이즈",  new[]{"단일","카오스","교란"}, SkillTargetType.SingleEnemy, SkillDamageType.Chaos,    "적 1체", "방어 무시 카오스 + 마나 감소", damageMult:1.6f, ignoreDefense:true);

        // ── 1소대 전용 스킬 (index 15~34) ──────────────────────
        // 서하
        Make(15, "기록 소거",    new[]{"단일","마법","해체"}, SkillTargetType.SingleEnemy, SkillDamageType.Magic,    "적 1체", "MATK 190% 마법 + 강화·마나 소거", damageMult:1.9f);
        Make(16, "복수 사격",    new[]{"전열","물리","광역"}, SkillTargetType.FrontRowEnemies, SkillDamageType.Physical, "전열 적 전체", "ATK 130% 물리 피해", damageMult:1.3f);
        Make(17, "백야 조준선",  new[]{"단일","물리","궁극"}, SkillTargetType.SingleEnemy, SkillDamageType.Physical,  "적 1체", "ATK 380% 물리 피해", damageMult:3.8f);
        // 이린
        Make(18, "공명 방벽",    new[]{"지원","보호막","아군 전체"}, SkillTargetType.AllAllies,  SkillDamageType.Shield,   "생존 모든 아군", "소형 보호막 부여", healMult:0.8f);
        Make(19, "동조 치유",    new[]{"회복","아군 전체","궁극"}, SkillTargetType.AllAllies,  SkillDamageType.Heal,    "생존 모든 아군", "MATK 220% 전체 회복", healMult:2.2f);
        // 소아
        Make(20, "집중 사격",    new[]{"단일","물리","3연타","판정"}, SkillTargetType.SingleEnemy, SkillDamageType.Physical, "적 1체", "3연타 물리 (빗나감50/명중100/약점150%)", damageMult:1f, isSoaMultiHit:true);
        Make(21, "무차별 사격",  new[]{"광역","물리","판정"}, SkillTargetType.AllEnemies,  SkillDamageType.Physical,  "모든 적", "물리 피해 각 타격마다 판정", damageMult:1f, isSoaMultiHit:true);
        Make(22, "각성의 순간",  new[]{"단일","물리","궁극","확정"}, SkillTargetType.SingleEnemy, SkillDamageType.Physical,  "적 1체", "ATK 350% 확정 물리 피해 (판정 없음)", damageMult:3.5f);
        // 유란
        Make(23, "로직 월",      new[]{"지원","보호막","아군 전체"}, SkillTargetType.AllAllies,  SkillDamageType.Shield,   "생존 모든 아군", "소형 보호막 부여", healMult:0.8f);
        Make(24, "방어 돌파",    new[]{"단일","물리","자기강화"}, SkillTargetType.SingleEnemy, SkillDamageType.Physical,  "적 1체", "ATK 130% 물리 + 자신 보호막", damageMult:1.3f);
        Make(25, "절대 방어",    new[]{"지원","보호막","아군 전체","궁극"}, SkillTargetType.AllAllies, SkillDamageType.Shield, "생존 모든 아군", "대형 보호막 부여", healMult:1.5f);
        // 세온
        Make(26, "전술 강화",    new[]{"버프","공격 강화","아군 전체"}, SkillTargetType.AllAllies,  SkillDamageType.Buff,    "생존 모든 아군", "ATK UP 부여");
        Make(27, "분석 사격",    new[]{"단일","마법","분석"}, SkillTargetType.SingleEnemy, SkillDamageType.Magic,    "적 1체", "MATK 180% 마법 피해", damageMult:1.8f);
        Make(28, "총력 명령",    new[]{"버프","공격 강화","아군 전체","궁극"}, SkillTargetType.AllAllies, SkillDamageType.Buff, "생존 모든 아군", "고배율 ATK UP 부여");
        // 연희
        Make(29, "블레이드 러시",new[]{"단일","물리","돌진"}, SkillTargetType.SingleEnemy, SkillDamageType.Physical,  "적 1체", "ATK 220% 물리 피해", damageMult:2.2f);
        Make(30, "사전 각성",    new[]{"단일","물리","자기강화"}, SkillTargetType.SingleEnemy, SkillDamageType.Physical,  "적 1체", "ATK UP 후 ATK 160% 물리 피해", damageMult:1.6f);
        Make(31, "그림자 처형",  new[]{"단일","물리","궁극"}, SkillTargetType.SingleEnemy, SkillDamageType.Physical,  "적 1체", "ATK 420% 물리 피해", damageMult:4.2f);
        // 화린
        Make(32, "지뢰 연쇄",    new[]{"전열","물리","광역"}, SkillTargetType.FrontRowEnemies, SkillDamageType.Physical, "전열 적 전체", "ATK 140% 물리 피해", damageMult:1.4f);
        Make(33, "열압 폭발",    new[]{"광역","물리","폭발"}, SkillTargetType.AllEnemies,  SkillDamageType.Physical,  "적 전체", "ATK 160% 물리 피해", damageMult:1.6f);
        Make(34, "최대 기폭",    new[]{"광역","물리","폭발","궁극"}, SkillTargetType.AllEnemies, SkillDamageType.Physical, "적 전체", "ATK 280% 물리 피해", damageMult:2.8f);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("BWN: 스킬 데이터 34개 생성 완료 → " + OUTPUT_PATH);
    }

    private static void Make(
        int index, string skillName, string[] tags,
        SkillTargetType targetType, SkillDamageType damageType,
        string targetDesc, string effectDesc,
        float damageMult = 1f, float healMult = 1f,
        int maxTargets = 0, bool isSoaMultiHit = false,
        bool ignoreDefense = false)
    {
        var asset = ScriptableObject.CreateInstance<SkillData>();
        asset.index        = index;
        asset.skillName    = skillName;
        asset.tags         = new List<string>(tags);
        asset.targetType   = targetType;
        asset.damageType   = damageType;
        asset.targetDesc   = targetDesc;
        asset.effectDesc   = effectDesc;
        asset.damageMult   = damageMult;
        asset.healMult     = healMult;
        asset.maxTargets   = maxTargets;
        asset.isSoaMultiHit = isSoaMultiHit;
        asset.ignoreDefense = ignoreDefense;

        string path = $"{OUTPUT_PATH}/Skill_{index:D2}_{skillName}.asset";
        AssetDatabase.CreateAsset(asset, path);
    }
}
