using UnityEngine;
using UnityEditor;
using System.IO;

public static class StageDataImporter
{
    private const string OUTPUT_PATH = "Assets/Data/Stages";

    [MenuItem("BWN/Import/LD 스테이지 데이터 생성")]
    public static void ImportAll()
    {
        if (!Directory.Exists(Application.dataPath + "/Data/Stages"))
            Directory.CreateDirectory(Application.dataPath + "/Data/Stages");

        CreateLdA7();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("BWN: 스테이지 데이터 생성 완료 → " + OUTPUT_PATH);
    }

    private static void CreateLdA7()
    {
        var s = ScriptableObject.CreateInstance<StageData>();
        s.stageId   = "ld-a7";
        s.stageType = "lineDefense";
        s.title     = "A-7 잔향 방어 훈련";
        s.subtitle  = "라인 디펜스 실험 모드";
        s.location  = "A-7구역 — 방어 훈련 구역";
        s.desc      = "6라운드 동안 방어선을 유지하라.";
        s.bgmMode   = "combat";
        s.rounds      = 8;
        s.distanceCap = 2;

        s.initialResources = new StageResources
        {
            defense = 200, stability = 200, erosion = 0
        };

        s.lanes.Add(new LaneDefinition { id = "A", laneName = "동관 복도",  blockCap = 3, hint = "일반 잔향체 다수 · 저지 요원 권장" });
        s.lanes.Add(new LaneDefinition { id = "B", laneName = "교실 앞",    blockCap = 3, hint = "생성자 근접 구역 · 안정화 요원 권장" });
        s.lanes.Add(new LaneDefinition { id = "C", laneName = "계단 통로",  blockCap = 3, hint = "빠른 잔향체 우회 경로 · 기동 요원 권장" });

        // Round 1
        s.waves.Add(new WaveData { round = 1, spawns = {
            new SpawnEntry { enemyIndex = 111, laneId = "A", distance = 3, blockCost = 1, breachDamage = 4, pressureGain = 2 },
            new SpawnEntry { enemyIndex = 111, laneId = "B", distance = 3, blockCost = 1, breachDamage = 4, pressureGain = 2 },
        }});

        // Round 2
        s.waves.Add(new WaveData { round = 2, spawns = {
            new SpawnEntry { enemyIndex = 111, laneId = "A", distance = 3, blockCost = 1, breachDamage = 4, pressureGain = 2 },
            new SpawnEntry { enemyIndex = 111, laneId = "C", distance = 3, blockCost = 1, breachDamage = 4, pressureGain = 2 },
            new SpawnEntry { enemyIndex = 112, laneId = "B", distance = 3, blockCost = 1, breachDamage = 5, pressureGain = 2 },
        }});

        // Round 3
        s.waves.Add(new WaveData { round = 3, spawns = {
            new SpawnEntry { enemyIndex = 111, laneId = "A", distance = 3, blockCost = 1, breachDamage = 4, pressureGain = 2 },
            new SpawnEntry { enemyIndex = 111, laneId = "A", distance = 3, blockCost = 1, breachDamage = 4, pressureGain = 2 },
            new SpawnEntry { enemyIndex = 112, laneId = "C", distance = 3, blockCost = 1, breachDamage = 5, pressureGain = 2 },
            new SpawnEntry { enemyIndex = 111, laneId = "B", distance = 3, blockCost = 1, breachDamage = 4, pressureGain = 2 },
        }});

        // Round 5
        s.waves.Add(new WaveData { round = 5, spawns = {
            new SpawnEntry { enemyIndex = 112, laneId = "A", distance = 3, blockCost = 1, breachDamage = 5, pressureGain = 2 },
            new SpawnEntry { enemyIndex = 113, laneId = "B", distance = 3, blockCost = 2, breachDamage = 7, pressureGain = 3 },
            new SpawnEntry { enemyIndex = 111, laneId = "C", distance = 3, blockCost = 1, breachDamage = 4, pressureGain = 2 },
            new SpawnEntry { enemyIndex = 111, laneId = "C", distance = 3, blockCost = 1, breachDamage = 4, pressureGain = 2 },
        }});

        // Round 7
        s.waves.Add(new WaveData { round = 7, spawns = {
            new SpawnEntry { enemyIndex = 113, laneId = "A", distance = 3, blockCost = 2, breachDamage = 7, pressureGain = 3 },
            new SpawnEntry { enemyIndex = 112, laneId = "B", distance = 3, blockCost = 1, breachDamage = 5, pressureGain = 2 },
            new SpawnEntry { enemyIndex = 112, laneId = "C", distance = 3, blockCost = 1, breachDamage = 5, pressureGain = 2 },
            new SpawnEntry { enemyIndex = 113, laneId = "C", distance = 3, blockCost = 2, breachDamage = 7, pressureGain = 3 },
        }});

        AssetDatabase.CreateAsset(s, OUTPUT_PATH + "/Stage_ld-a7.asset");
    }
}
