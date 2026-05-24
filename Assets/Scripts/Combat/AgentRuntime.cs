using UnityEngine;

/// <summary>전투 중 유닛 공통 런타임 상태</summary>
public abstract class AgentRuntime
{
    public int   speed;
    public int   str;
    public int   intelligence;
    public int   defense;
    public int   currentHp;
    public int   maxHp;
    public int   shield;

    public bool  IsAlive    => currentHp > 0;
    public float HpRatio    => maxHp > 0 ? (float)currentHp / maxHp : 0f;

    public virtual void TakeDamage(int amount)
    {
        int absorbed = Mathf.Min(shield, amount);
        shield    -= absorbed;
        amount    -= absorbed;
        currentHp  = Mathf.Max(0, currentHp - amount);
    }

    public virtual void Heal(int amount)
        => currentHp = Mathf.Min(maxHp, currentHp + amount);

    public virtual void AddShield(int amount)
        => shield += amount;
}

/// <summary>아군 유닛 런타임</summary>
public class AllyRuntime : AgentRuntime
{
    public AgentData       data;
    public SkillData       skill1Data;    // S1 (CD 2)
    public SkillData       skill2Data;    // S2 (CD 3)
    public SkillData       skillUltData;  // ULT (게이지)
    public SyncPassiveData syncPassive => data?.syncPassive ?? new SyncPassiveData();

    public string agentName  => data?.agentName ?? "";
    public string row;       // "front" | "back"
    public string laneId;    // "A" | "B" | "C"

    // 스킬 쿨타임/게이지
    public int   skillGauge    = 0;   // 0~100
    public int   skill1CdLeft  = 0;
    public int   skill2CdLeft  = 0;

    // 심연 감응
    public int   syncLevel           = 25;
    public int   syncExplodeTurnsLeft = 0;

    // 버프
    public float atkUpBuff = 1f;

    public static AllyRuntime From(AgentData d, SkillData s1, SkillData s2, SkillData sUlt, string row, string lane)
    {
        int hp = (d.vitality + 1) * 20;
        return new AllyRuntime
        {
            data         = d,
            skill1Data   = s1,
            skill2Data   = s2,
            skillUltData = sUlt,
            str          = d.str,
            intelligence = d.intelligence,
            defense      = d.defense,
            speed        = d.speed,
            maxHp        = hp,
            currentHp    = hp,
            row          = row,
            laneId       = lane,
        };
    }
}

/// <summary>적 유닛 런타임</summary>
public class EnemyRuntime : AgentRuntime
{
    public EnemyData data;
    public string    enemyName  => data?.enemyName ?? "";
    public string    laneId;
    public int       distance;   // 현재 거리 (1=전열 인접)
    public int       blockCost;
    public int       breachDamage;

    public static EnemyRuntime From(EnemyData d, string lane, int dist, int blockCost, int breachDmg)
    {
        int hp = (d.vitality + 1) * 15;
        return new EnemyRuntime
        {
            data         = d,
            str          = d.str,
            intelligence = d.intelligence,
            defense      = d.defense,
            speed        = d.speed,
            maxHp        = hp,
            currentHp    = hp,
            laneId       = lane,
            distance     = dist,
            blockCost    = blockCost,
            breachDamage = breachDmg,
        };
    }
}
