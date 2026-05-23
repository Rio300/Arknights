using System;
using System.Collections.Generic;
using UnityEngine;

// 웨이브 내 적 1개 스폰 정보
[Serializable]
public class SpawnEntry
{
    public int    enemyIndex;
    public string laneId;
    public int    distance     = 3;
    public int    blockCost    = 1;
    public int    breachDamage = 4;
    public int    pressureGain = 2;
}

// 라운드별 웨이브
[Serializable]
public class WaveData
{
    public int             round;
    public List<SpawnEntry> spawns = new();
}

// 구역(레인) 정의
[Serializable]
public class LaneDefinition
{
    public string id;
    public string laneName;
    public int    blockCap = 3;
    [TextArea] public string hint;
}

// 스테이지 초기 자원
[Serializable]
public class StageResources
{
    public int defense   = 200;
    public int stability = 200;
    public int erosion   = 0;
}

[CreateAssetMenu(fileName = "New Stage", menuName = "BWN/Stage Data")]
public class StageData : ScriptableObject
{
    [Header("기본 정보")]
    public string stageId;
    public string stageType; // "lineDefense" | "combat" | "encounter"
    public string title;
    public string subtitle;
    public string location;
    [TextArea] public string desc;
    public string bgmMode;

    [Header("라인 디펜스 설정")]
    public int              rounds      = 8;
    public int              distanceCap = 2;
    public StageResources   initialResources = new();
    public List<LaneDefinition> lanes  = new();
    public List<WaveData>       waves  = new();
}
