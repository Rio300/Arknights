using UnityEngine;
using UnityEditor;
using System.IO;

public static class EnemyDataImporter
{
    private const string OUTPUT_PATH = "Assets/Data/Enemies";

    [MenuItem("BWN/Import/전체 적 데이터 생성")]
    public static void ImportAll()
    {
        if (!Directory.Exists(Application.dataPath + "/Data/Enemies"))
            Directory.CreateDirectory(Application.dataPath + "/Data/Enemies");

        // ── 스토리 적 ──────────────────────────────────────────
        CreateEnemy(new EnemyDef
        {
            index = 101, no = "E01", enemyName = "의자의 잔향체", role = "잔향체",
            desc = "얼굴 자리에 텅 빈 교실 의자가 박힌 잔향체. 인식받지 못한 고통이 구역 안에서 굳어진 존재다.",
            str = 1, intel = 0, defense = 1, resistance = 1, vitality = 1, range = 1, speed = 1,
        });

        CreateEnemy(new EnemyDef
        {
            index = 102, no = "E02", enemyName = "검은 비의 잔상", role = "잔향체",
            desc = "검은 빗물 속에서 솟아나는 빠른 잔상. 전열을 흔들기 위해 달려든다.",
            str = 2, intel = 0, defense = 0, resistance = 1, vitality = 1, range = 1, speed = 1,
        });

        CreateEnemy(new EnemyDef
        {
            index = 103, no = "E03", enemyName = "가해자 형상", role = "잔향체",
            desc = "유나의 트라우마 핵심이 응결된 최상위 잔향체. 교복은 남아 있지만 얼굴이 뭉개져 있다.",
            str = 1, intel = 1, defense = 2, resistance = 2, vitality = 2, range = 1, speed = 1,
            hasEnragedForm = true,
        });

        CreateEnemy(new EnemyDef
        {
            index = 104, no = "E03-R", enemyName = "가해자 형상 (광폭화)", role = "잔향체",
            desc = "억압 반응이 전면으로 올라온 최상위 잔향체. 서하의 접촉 동조 이후 2차 광폭화 상태다.",
            str = 2, intel = 1, defense = 2, resistance = 2, vitality = 2, range = 1, speed = 1,
        });

        // ── 라인 디펜스 전용 적 ────────────────────────────────
        CreateEnemy(new EnemyDef
        {
            index = 111, no = "LD-E01", enemyName = "일반 잔향체", role = "잔향체",
            desc = "기본 접근 잔향체. 꾸준히 방어선을 향해 나아간다.",
            str = 1, intel = 0, defense = 0, resistance = 1, vitality = 1, range = 1, speed = 1,
            isLD = true,
        });

        CreateEnemy(new EnemyDef
        {
            index = 112, no = "LD-E02", enemyName = "빠른 잔향체", role = "잔향체",
            desc = "빠르게 접근하는 잔향체. 가까운 거리에서 등장한다.",
            str = 1, intel = 0, defense = 0, resistance = 1, vitality = 1, range = 1, speed = 1,
            isLD = true,
        });

        CreateEnemy(new EnemyDef
        {
            index = 113, no = "LD-E03", enemyName = "무거운 잔향체", role = "잔향체",
            desc = "HP가 높고 저지 비용이 크다. 두 명이 막아야 한다.",
            str = 1, intel = 0, defense = 1, resistance = 1, vitality = 2, range = 1, speed = 1,
            isLD = true,
        });

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("BWN: 적 데이터 7개 생성 완료 → " + OUTPUT_PATH);
    }

    private static void CreateEnemy(EnemyDef d)
    {
        var asset = ScriptableObject.CreateInstance<EnemyData>();
        asset.index       = d.index;
        asset.no          = d.no;
        asset.enemyName   = d.enemyName;
        asset.role        = d.role;
        asset.desc        = d.desc;
        asset.str         = d.str;
        asset.intelligence = d.intel;
        asset.defense     = d.defense;
        asset.resistance  = d.resistance;
        asset.vitality    = d.vitality;
        asset.range       = d.range;
        asset.speed       = d.speed;
        asset.skill0      = -1;
        asset.isLDEnemy   = d.isLD;

        string path = $"{OUTPUT_PATH}/Enemy_{d.index:D3}_{d.enemyName}.asset";
        AssetDatabase.CreateAsset(asset, path);
    }

    private class EnemyDef
    {
        public int index; public string no, enemyName, role, desc;
        public int str, intel, defense, resistance, vitality, range, speed;
        public bool isLD, hasEnragedForm;
    }
}
