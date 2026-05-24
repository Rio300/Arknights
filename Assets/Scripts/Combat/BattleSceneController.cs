using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// 전투 씬의 진입점. 모든 시스템을 초기화하고 연결한다.
/// Hierarchy: BattleScene 오브젝트에 부착.
/// </summary>
public class BattleSceneController : MonoBehaviour
{
    [Header("시스템 참조")]
    public TurnManager        turnManager;
    public SyncSystem         syncSystem;
    public LaneDefenseManager laneManager;

    [Header("UI 참조")]
    public LaneHUD   laneHUD;
    public ActionBar actionBar;

    [Header("스테이지 설정")]
    public StageData           stage;
    public List<AgentData>     selectedAgents = new(); // 파티 편성에서 전달받음
    public List<SkillData>     allSkills      = new(); // 전체 스킬 풀

    [Header("배치 설정 (임시 — 추후 PartySetup에서 전달)")]
    public List<string>        agentRows  = new(); // "front" or "back" (선택 순서대로)
    public List<string>        agentLanes = new(); // "A", "B", "C"

    // ── 시작 ───────────────────────────────────────────────────

    private void Start()
    {
        // GameManager에서 파티 데이터 수신
        GameManager.Instance?.InjectIntoBattleScene(this);

        // 시스템 연결
        turnManager.syncSystem  = syncSystem;
        turnManager.laneManager = laneManager;
        laneManager.stage       = stage;

        // 이벤트 연결
        turnManager.OnTurnStart .AddListener(OnTurnStart);
        turnManager.OnTurnEnd   .AddListener(OnTurnEnd);
        turnManager.OnBattleEnd .AddListener(OnBattleEnd);
        laneManager.OnBattleResult.AddListener(OnBattleResult);

        // 아군 런타임 생성
        var allies = BuildAllies();

        // UI 초기화
        laneHUD?.Init(laneManager);
        actionBar?.Init(turnManager);

        // 라인 디펜스 초기화
        laneManager.Init(allies);

        // 전투 시작
        var enemies = new List<EnemyRuntime>(); // 초기 적은 SpawnWave에서 생성됨
        turnManager.StartBattle(allies, enemies);

        laneHUD?.RefreshRound(1, stage.rounds);
    }

    // ── 아군 생성 ──────────────────────────────────────────────

    private List<AllyRuntime> BuildAllies()
    {
        var allies = new List<AllyRuntime>();

        for (int i = 0; i < selectedAgents.Count; i++)
        {
            var data  = selectedAgents[i];
            var s1    = FindSkill(data.skill0);   // skill0 = S1
            var s2    = FindSkill(data.skill1);   // skill1 = S2
            var sUlt  = FindSkill(data.skillUlt);
            string row  = i < agentRows.Count  ? agentRows[i]  : "front";
            string lane = i < agentLanes.Count ? agentLanes[i] : "A";

            allies.Add(AllyRuntime.From(data, s1, s2, sUlt, row, lane));
        }

        return allies;
    }

    private SkillData FindSkill(int index)
        => allSkills.FirstOrDefault(s => s.index == index);

    // ── 이벤트 콜백 ────────────────────────────────────────────

    private void OnTurnStart(AgentRuntime actor)
    {
        actionBar?.OnActorTurnStart(actor);

        // 전체 카드 갱신
        laneHUD?.RefreshResources(
            laneManager.Defense,
            stage.initialResources.defense,
            laneManager.Stability,
            laneManager.Erosion);
    }

    private void OnTurnEnd(AgentRuntime actor)
    {
        actionBar?.OnActorTurnEnd(actor);
    }

    private void OnBattleEnd()
    {
        Debug.Log("전투 종료");
    }

    private void OnBattleResult(bool victory)
    {
        Debug.Log(victory ? "방어 성공!" : "방어 실패");
        GameManager.Instance?.OnBattleComplete(victory);
    }
}
