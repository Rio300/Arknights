using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 라인 디펜스 구역(레인) 상태와 웨이브 스폰을 관리한다.
/// TurnManager가 턴 완료 시 OnTurnComplete()를 호출한다.
/// </summary>
public class LaneDefenseManager : MonoBehaviour
{
    [Header("스테이지")]
    public StageData stage;

    [Header("적 데이터 풀 (index로 조회)")]
    public List<EnemyData> enemyDataPool = new();

    // 이벤트
    public UnityEvent<string>      OnLaneLog      = new();
    public UnityEvent<LaneState>   OnLaneUpdated  = new();
    public UnityEvent<bool>        OnBattleResult = new(); // true=승리

    // 구역 상태
    private Dictionary<string, LaneState> _lanes = new();

    // 전체 자원
    public int Defense   { get; private set; }
    public int Stability { get; private set; }
    public int Erosion   { get; private set; }

    private int _currentRound = 0;
    private int _turnCount    = 0; // 이번 라운드 내 턴 카운트

    // ── 초기화 ─────────────────────────────────────────────────

    public void Init(List<AllyRuntime> allies)
    {
        Defense   = stage.initialResources.defense;
        Stability = stage.initialResources.stability;
        Erosion   = stage.initialResources.erosion;

        _lanes.Clear();
        foreach (var laneDef in stage.lanes)
        {
            _lanes[laneDef.id] = new LaneState
            {
                laneId   = laneDef.id,
                laneName = laneDef.laneName,
                blockCap = laneDef.blockCap,
                allies   = allies.Where(a => a.laneId == laneDef.id).ToList(),
            };
        }

        _currentRound = 1;
        SpawnWave(_currentRound);
    }

    // ── 웨이브 스폰 ────────────────────────────────────────────

    private void SpawnWave(int round)
    {
        var wave = stage.waves.FirstOrDefault(w => w.round == round);
        if (wave == null) return;

        foreach (var spawn in wave.spawns)
        {
            var data   = enemyDataPool.FirstOrDefault(e => e.index == spawn.enemyIndex);
            if (data == null) continue;

            var enemy  = EnemyRuntime.From(data, spawn.laneId, spawn.distance, spawn.blockCost, spawn.breachDamage);
            if (_lanes.TryGetValue(spawn.laneId, out var lane))
            {
                lane.enemies.Add(enemy);
                NotifyLane(lane);
            }
        }

        Log($"라운드 {round} 웨이브 스폰 완료");
    }

    // ── 턴 완료 콜백 ───────────────────────────────────────────

    public void OnTurnComplete()
    {
        _turnCount++;

        // 적 이동 처리
        MoveEnemies();

        // 라운드당 총 턴 수 = 전체 유닛 수 기준으로 TurnManager가 관리.
        // 여기서는 모든 적이 사라졌을 때 다음 라운드로 진행.
        if (AllEnemiesDefeated())
        {
            _currentRound++;
            _turnCount = 0;

            if (_currentRound > stage.rounds)
            {
                OnBattleResult.Invoke(true);
                return;
            }

            SpawnWave(_currentRound);
        }
    }

    // ── 적 이동 ────────────────────────────────────────────────

    private void MoveEnemies()
    {
        foreach (var lane in _lanes.Values)
        {
            foreach (var enemy in lane.enemies.Where(e => e.IsAlive).ToList())
            {
                enemy.distance = Mathf.Max(1, enemy.distance - 1);

                if (enemy.distance <= 1)
                {
                    // 전열 아군이 있으면 저지, 없으면 돌파
                    bool blocked = TryBlock(lane, enemy);
                    if (!blocked)
                    {
                        Breach(enemy);
                        lane.enemies.Remove(enemy);
                    }
                }
            }

            NotifyLane(lane);
        }
    }

    private bool TryBlock(LaneState lane, EnemyRuntime enemy)
    {
        int blockers = lane.allies.Count(a => a.IsAlive && a.row == "front");
        if (blockers >= enemy.blockCost)
        {
            Log($"[{lane.laneId}] {enemy.enemyName} 저지됨");
            return true;
        }
        return false;
    }

    private void Breach(EnemyRuntime enemy)
    {
        Defense  -= enemy.breachDamage;
        Erosion  += enemy.blockCost * 5;
        Log($"방어선 돌파! 피해 -{enemy.breachDamage} (방어선 잔여: {Defense})");

        if (Defense <= 0)
            OnBattleResult.Invoke(false);
    }

    // ── TurnManager가 사용하는 타깃 조회 ───────────────────────

    public EnemyRuntime GetFrontEnemy()
    {
        // 현재 활성 레인에서 거리가 가장 짧은 적 반환
        return _lanes.Values
            .SelectMany(l => l.enemies)
            .Where(e => e.IsAlive)
            .OrderBy(e => e.distance)
            .FirstOrDefault();
    }

    public List<EnemyRuntime> GetEnemyTargets(SkillTargetType targetType)
    {
        var all = _lanes.Values.SelectMany(l => l.enemies).Where(e => e.IsAlive).ToList();
        return targetType switch
        {
            SkillTargetType.AllEnemies      => all,
            SkillTargetType.FrontRowEnemies => all.Where(e => e.distance <= 1).ToList(),
            SkillTargetType.SingleEnemy     => all.OrderBy(e => e.distance).Take(1).ToList(),
            SkillTargetType.FanShape        => GetFanTargets(),
            _                               => all,
        };
    }

    /// <summary>
    /// 부채꼴 판정: 활성 레인별로 최전선 적 1체씩 선택한다.
    /// 레인이 3개면 최대 3체, 빈 레인은 제외.
    /// </summary>
    private List<EnemyRuntime> GetFanTargets()
    {
        var result = new List<EnemyRuntime>();
        foreach (var lane in _lanes.Values)
        {
            var front = lane.enemies
                .Where(e => e.IsAlive)
                .OrderBy(e => e.distance)
                .FirstOrDefault();
            if (front != null)
                result.Add(front);
        }
        return result;
    }

    public List<AllyRuntime> GetActiveAllies()
        => _lanes.Values.SelectMany(l => l.allies).Where(a => a.IsAlive).ToList();

    public LaneState GetLane(string laneId)
        => _lanes.TryGetValue(laneId, out var l) ? l : null;

    public bool CheckVictory()
        => _currentRound > stage.rounds && AllEnemiesDefeated();

    // ── 유틸 ───────────────────────────────────────────────────

    private bool AllEnemiesDefeated()
        => _lanes.Values.All(l => l.enemies.All(e => !e.IsAlive));

    private void NotifyLane(LaneState lane)
        => OnLaneUpdated.Invoke(lane);

    private void Log(string msg)
        => OnLaneLog.Invoke(msg);
}

// ── 구역 상태 데이터 ────────────────────────────────────────────

public class LaneState
{
    public string           laneId;
    public string           laneName;
    public int              blockCap;
    public List<AllyRuntime>  allies  = new();
    public List<EnemyRuntime> enemies = new();

    public bool IsWiped => allies.All(a => !a.IsAlive);
}
