using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 씬 전환과 파티 데이터 전달을 담당하는 싱글톤.
/// DontDestroyOnLoad로 씬 전환 간 데이터를 유지한다.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("씬 이름")]
    public string partySetupSceneName = "PartySetup";
    public string battleSceneName     = "BattleScene";

    // 씬 전환 시 전달할 파티 데이터
    public List<AgentData> PendingAgents { get; private set; } = new();
    public List<string>    PendingRows   { get; private set; } = new();
    public List<string>    PendingLanes  { get; private set; } = new();
    public List<SkillData> PendingSkills { get; private set; } = new();
    public StageData       PendingStage  { get; private set; }

    // 전투 결과
    public bool LastBattleVictory { get; private set; }

    // ── 초기화 ─────────────────────────────────────────────────

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // ── 씬 전환 ────────────────────────────────────────────────

    public void GoToPartySetup()
        => SceneManager.LoadScene(partySetupSceneName);

    public void StartLinDefenseBattle(
        List<AgentData> agents,
        List<string>    rows,
        List<string>    lanes,
        List<SkillData> skills,
        StageData       stage)
    {
        PendingAgents = agents;
        PendingRows   = rows;
        PendingLanes  = lanes;
        PendingSkills = skills;
        PendingStage  = stage;

        SceneManager.LoadScene(battleSceneName);
    }

    public void OnBattleComplete(bool victory)
    {
        LastBattleVictory = victory;
        // 결과 화면 또는 파티 편성으로 복귀
        GoToPartySetup();
    }

    // ── BattleSceneController 연동 ─────────────────────────────

    /// <summary>
    /// BattleSceneController가 Start()에서 호출해 파티 데이터를 수신한다.
    /// </summary>
    public void InjectIntoBattleScene(BattleSceneController controller)
    {
        if (PendingAgents == null || PendingAgents.Count == 0) return;

        controller.selectedAgents = PendingAgents;
        controller.agentRows      = PendingRows;
        controller.agentLanes     = PendingLanes;
        controller.allSkills      = PendingSkills;
        controller.stage          = PendingStage;
    }
}
