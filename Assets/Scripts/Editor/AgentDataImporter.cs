using UnityEngine;
using UnityEditor;
using System.IO;

public static class AgentDataImporter
{
    private const string OUTPUT_PATH = "Assets/Data/Agents";

    [MenuItem("BWN/Import/전체 요원 데이터 생성")]
    public static void ImportAll()
    {
        if (!Directory.Exists(Application.dataPath + "/Data/Agents"))
            Directory.CreateDirectory(Application.dataPath + "/Data/Agents");

        CreateAgent(new AgentDef
        {
            index = 1, no = "07", agentName = "서하", hanja = "瑞河",
            role = "분대장",
            desc = "제8관측국 경계반 최전선의 분대장. 냉철한 판단력과 완벽한 사격 정밀도로 현장팀을 이끈다.",
            squad = "squad1", str = 3, intel = 2, defense = 1, resistance = 1,
            vitality = 2, range = 2, speed = 1,
            skill0 = 0, skill0Cd = 2, skill1 = 15, skill1Cd = 3, skillUlt = 16,
            modeStory = true, modeBattle = true, modeLineDefense = true,
            cold      = new P { selfAtkMult = 1.5f, receivedHealMult = 0.6f },
            resonance = new P { selfAtkMult = 1.25f, teamAtkMult = 1.25f },
            explode   = new P { selfAtkMult = 1.8f },
        });

        CreateAgent(new AgentDef
        {
            index = 2, no = "12", agentName = "유란", hanja = "柔瀾",
            role = "부분대장",
            desc = "철벽 같은 방어 로직을 보유한 부분대장. 어떤 현실 왜곡도 그녀의 방패를 뚫지 못한다.",
            squad = "squad1", str = 1, intel = 0, defense = 3, resistance = 3,
            vitality = 2, range = 1, speed = 1,
            skill0 = 22, skill0Cd = 2, skill1 = 23, skill1Cd = 3, skillUlt = 24,
            modeStory = false, modeBattle = true, modeLineDefense = true,
            cold      = new P { shieldMult = 1.3f },
            resonance = new P { shieldMult = 1.5f },
            explode   = new P { shieldMult = 2.2f, selfAtkMult = 1.35f },
        });

        CreateAgent(new AgentDef
        {
            index = 3, no = "44", agentName = "이린", hanja = "理潾",
            role = "힐러",
            desc = "전장에서 소멸해가는 동료를 붙잡는 마지막 손. 복원 데이터를 송신해 팀을 살려낸다.",
            squad = "squad1", str = 0, intel = 2, defense = 1, resistance = 1,
            vitality = 2, range = 2, speed = 1,
            skill0 = 2, skill0Cd = 2, skill1 = 17, skill1Cd = 3, skillUlt = 18,
            modeStory = true, modeBattle = true, modeLineDefense = true,
            cold      = new P { selfHealMult = 0.7f, selfMagicDmgMult = 1.3f },
            resonance = new P { selfHealMult = 1.3f, healReducesTargetSync = 5 },
            explode   = new P { cannotHealAllies = true, selfMagicDmgMult = 2.0f },
        });

        CreateAgent(new AgentDef
        {
            index = 4, no = "52", agentName = "세온", hanja = "世穩",
            role = "서포터",
            desc = "전술 지원 전문가. 팀의 전투 데이터를 실시간 분석해 최적의 강화 신호를 발신한다.",
            squad = "squad1", str = 2, intel = 0, defense = 1, resistance = 1,
            vitality = 2, range = 1, speed = 1,
            skill0 = 25, skill0Cd = 2, skill1 = 26, skill1Cd = 3, skillUlt = 27,
            modeStory = false, modeBattle = true, modeLineDefense = true,
            cold      = new P { selfAtkMult = 1.3f },
            resonance = new P { atkUpMult = 1.3f },
            explode   = new P { selfAtkMult = 1.6f, atkUpMult = 1.6f },
        });

        CreateAgent(new AgentDef
        {
            index = 5, no = "68", agentName = "연희", hanja = "",
            role = "암살자",
            desc = "그림자 속에서 출현해 핵심 표적을 단일 타격으로 제거한다. 냉혹하고 빠르다.",
            squad = "squad1", str = 3, intel = 1, defense = 1, resistance = 1,
            vitality = 1, range = 1, speed = 1,
            skill0 = 28, skill0Cd = 2, skill1 = 29, skill1Cd = 3, skillUlt = 30,
            modeStory = false, modeBattle = true, modeLineDefense = true,
            cold      = new P { selfAtkMult = 1.6f },
            resonance = new P { killGaugeBonus = 20 },
            explode   = new P { selfAtkMult = 2.2f },
        });

        CreateAgent(new AgentDef
        {
            index = 6, no = "81", agentName = "화린", hanja = "",
            role = "폭파 전문가",
            desc = "광역 폭발로 적 진형을 붕괴시키는 파괴 전문가. 미소 뒤에 무자비함이 숨어있다.",
            squad = "squad1", str = 2, intel = 1, defense = 1, resistance = 1,
            vitality = 1, range = 2, speed = 1,
            skill0 = 31, skill0Cd = 2, skill1 = 32, skill1Cd = 3, skillUlt = 33,
            modeStory = false, modeBattle = true, modeLineDefense = true,
            cold      = new P { selfAtkMult = 1.15f },
            resonance = new P { aoeDamageMult = 1.35f },
            explode   = new P { selfAtkMult = 1.7f, aoeDamageMult = 1.5f },
        });

        CreateAgent(new AgentDef
        {
            index = 7, no = "99", agentName = "소아", hanja = "",
            role = "신입",
            desc = "데이터는 부족하지만 현장 적응력만큼은 발군. 아직 각성하지 않은 가능성의 원석.",
            squad = "squad1", str = 2, intel = 1, defense = 1, resistance = 1,
            vitality = 1, range = 1, speed = 1, basicHits = 2,
            skill0 = 19, skill0Cd = 2, skill1 = 20, skill1Cd = 3, skillUlt = 21,
            modeStory = true, modeBattle = true, modeLineDefense = true,
            cold      = new P { soaMissDelta = -0.10f, soaCritDelta = 0.10f },
            resonance = new P { soaFirstHitGuaranteed = true },
            explode   = new P { soaMissForce = 0.50f, soaCritForce = 0.50f },
        });

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("BWN: 요원 데이터 7개 생성 완료 → " + OUTPUT_PATH);
    }

    // ── 내부 헬퍼 ──────────────────────────────────────────────

    private static void CreateAgent(AgentDef d)
    {
        var asset = ScriptableObject.CreateInstance<AgentData>();
        asset.index        = d.index;
        asset.no           = d.no;
        asset.agentName    = d.agentName;
        asset.hanja        = d.hanja;
        asset.role         = d.role;
        asset.desc         = d.desc;
        asset.squad        = d.squad;
        asset.str          = d.str;
        asset.intelligence = d.intel;
        asset.defense      = d.defense;
        asset.resistance   = d.resistance;
        asset.vitality     = d.vitality;
        asset.range        = d.range;
        asset.speed        = d.speed;
        asset.skill0       = d.skill0;
        asset.skill0Cd     = d.skill0Cd;
        asset.skill1       = d.skill1;
        asset.skill1Cd     = d.skill1Cd;
        asset.skillUlt     = d.skillUlt;
        asset.basicHits    = d.basicHits > 0 ? d.basicHits : 1;
        asset.modeStory       = d.modeStory;
        asset.modeBattle      = d.modeBattle;
        asset.modeLineDefense = d.modeLineDefense;

        Apply(asset.syncPassive.cold,      d.cold);
        Apply(asset.syncPassive.resonance, d.resonance);
        Apply(asset.syncPassive.explode,   d.explode);

        string path = $"{OUTPUT_PATH}/Agent_{d.index:D2}_{d.agentName}.asset";
        AssetDatabase.CreateAsset(asset, path);
    }

    private static void Apply(SyncZonePassive target, P src)
    {
        if (src == null) return;
        target.selfAtkMult           = src.selfAtkMult;
        target.teamAtkMult           = src.teamAtkMult;
        target.receivedHealMult      = src.receivedHealMult;
        target.selfHealMult          = src.selfHealMult;
        target.selfMagicDmgMult      = src.selfMagicDmgMult;
        target.shieldMult            = src.shieldMult;
        target.aoeDamageMult         = src.aoeDamageMult;
        target.atkUpMult             = src.atkUpMult;
        target.healReducesTargetSync = src.healReducesTargetSync;
        target.killGaugeBonus        = src.killGaugeBonus;
        target.cannotHealAllies      = src.cannotHealAllies;
        target.soaMissDelta          = src.soaMissDelta;
        target.soaCritDelta          = src.soaCritDelta;
        target.soaFirstHitGuaranteed = src.soaFirstHitGuaranteed;
        target.soaMissForce          = src.soaMissForce;
        target.soaCritForce          = src.soaCritForce;
    }

    // 임시 데이터 전달용 클래스
    private class AgentDef
    {
        public int index; public string no, agentName, hanja, role, desc, squad;
        public int str, intel, defense, resistance, vitality, range, speed;
        public int skill0, skill0Cd, skill1, skill1Cd, skillUlt, basicHits;
        public bool modeStory, modeBattle, modeLineDefense;
        public P cold, resonance, explode;
    }

    private class P
    {
        public float selfAtkMult = 1f, teamAtkMult = 1f, receivedHealMult = 1f;
        public float selfHealMult = 1f, selfMagicDmgMult = 1f, shieldMult = 1f;
        public float aoeDamageMult = 1f, atkUpMult = 1f;
        public int   healReducesTargetSync, killGaugeBonus;
        public bool  cannotHealAllies, soaFirstHitGuaranteed;
        public float soaMissDelta, soaCritDelta, soaMissForce, soaCritForce;
    }
}
