using UnityEngine;

public static class GameConstants
{
    // 전투 기본 수치
    public const int   DEF_COEFF               = 24;
    public const int   MANA_GAIN_ON_ATTACK      = 15;
    public const int   GAUGE_ON_BASIC           = 25;
    public const int   GAUGE_ON_SKILL1          = 35;
    public const int   GAUGE_ON_SKILL2          = 45;
    public const float ENEMY_FRONT_TARGET_CHANCE = 0.75f;

    // 심연 감응 상수
    public const int SYNC_START            = 25;
    public const int SYNC_TURN_GAIN        = 3;
    public const int SYNC_DAMAGE_GAIN      = 8;
    public const int SYNC_BLOCK_REDUCE     = 12;
    public const int SYNC_HEAL_REDUCE      = 3;
    public const int SYNC_KILL_REDUCE      = 5;
    public const int SYNC_RESET            = 25;
    public const int SYNC_EXPLODE_DURATION = 2;

    // 심연 감응 구간 경계
    public const int SYNC_COLD_MAX      = 33;
    public const int SYNC_RESONANCE_MAX = 66;
    public const int SYNC_ERODE_MAX     = 99;

    public static SyncZone GetSyncZone(int syncLevel)
    {
        if (syncLevel <= SYNC_COLD_MAX)      return SyncZone.Cold;
        if (syncLevel <= SYNC_RESONANCE_MAX) return SyncZone.Resonance;
        if (syncLevel <= SYNC_ERODE_MAX)     return SyncZone.Erode;
        return SyncZone.Explode;
    }
}

public enum SyncZone { Cold, Resonance, Erode, Explode }
