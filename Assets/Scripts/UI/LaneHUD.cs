using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// A/B/C 구역 탭과 선택 구역 상세 패널을 관리한다.
/// </summary>
public class LaneHUD : MonoBehaviour
{
    [Header("구역 탭 버튼 (A/B/C 순서)")]
    public List<Button>          laneTabButtons   = new();
    public List<TextMeshProUGUI> laneTabLabels    = new();
    public List<Image>           laneTabHighlight = new();

    [Header("선택 구역 상세 패널")]
    public TextMeshProUGUI selectedLaneTitle;
    public TextMeshProUGUI selectedLaneHint;
    public Transform       allyCardContainer;   // AgentCard 프리팹 부모
    public Transform       enemyCardContainer;  // EnemyCard 프리팹 부모

    [Header("방어선 자원 표시")]
    public TextMeshProUGUI defenseText;
    public TextMeshProUGUI stabilityText;
    public TextMeshProUGUI erosionText;
    public Slider          defenseBar;

    [Header("라운드/로그")]
    public TextMeshProUGUI roundText;
    public TextMeshProUGUI logText;

    [Header("프리팹")]
    public AgentCard agentCardPrefab;
    public EnemyCard enemyCardPrefab;

    // 색상
    private static readonly Color TAB_ACTIVE   = new Color(0.2f, 0.6f, 1f);
    private static readonly Color TAB_INACTIVE = new Color(0.15f, 0.15f, 0.2f);

    private LaneDefenseManager _laneManager;
    private string             _selectedLaneId = "A";
    private List<string>       _laneIds        = new() { "A", "B", "C" };

    // 카드 캐시
    private Dictionary<string, AgentCard>  _allyCards  = new();
    private Dictionary<string, EnemyCard>  _enemyCards = new();

    // ── 초기화 ─────────────────────────────────────────────────

    public void Init(LaneDefenseManager laneManager)
    {
        _laneManager = laneManager;

        // 탭 버튼 이벤트 연결
        for (int i = 0; i < laneTabButtons.Count && i < _laneIds.Count; i++)
        {
            string id = _laneIds[i];
            laneTabButtons[i].onClick.AddListener(() => SelectLane(id));
        }

        // 초기 구역 선택
        SelectLane("A");

        // 자원 갱신 구독
        laneManager.OnLaneUpdated.AddListener(OnLaneUpdated);
        laneManager.OnLaneLog.AddListener(AppendLog);
    }

    // ── 구역 선택 ──────────────────────────────────────────────

    public void SelectLane(string laneId)
    {
        _selectedLaneId = laneId;

        for (int i = 0; i < _laneIds.Count; i++)
        {
            bool active = _laneIds[i] == laneId;
            if (i < laneTabHighlight.Count && laneTabHighlight[i])
                laneTabHighlight[i].color = active ? TAB_ACTIVE : TAB_INACTIVE;
        }

        RefreshSelectedPanel();
    }

    // ── 패널 갱신 ──────────────────────────────────────────────

    private void RefreshSelectedPanel()
    {
        if (_laneManager == null) return;

        var lane = _laneManager.GetLane(_selectedLaneId);
        if (lane == null) return;

        if (selectedLaneTitle) selectedLaneTitle.text = $"[{lane.laneId}] {lane.laneName}";

        // 아군 카드 갱신
        RefreshAllyCards(lane);

        // 적 카드 갱신
        RefreshEnemyCards(lane);
    }

    private void RefreshAllyCards(LaneState lane)
    {
        if (allyCardContainer == null || agentCardPrefab == null) return;

        // 새 카드 생성 또는 기존 카드 갱신
        foreach (var ally in lane.allies)
        {
            string key = ally.agentName + lane.laneId;
            if (!_allyCards.TryGetValue(key, out var card))
            {
                card = Instantiate(agentCardPrefab, allyCardContainer);
                card.Init(ally);
                _allyCards[key] = card;
            }
            else
            {
                card.Refresh();
            }
        }
    }

    private void RefreshEnemyCards(LaneState lane)
    {
        if (enemyCardContainer == null || enemyCardPrefab == null) return;

        // 기존 카드 정리
        foreach (Transform child in enemyCardContainer)
            Destroy(child.gameObject);
        _enemyCards.Clear();

        foreach (var enemy in lane.enemies)
        {
            if (!enemy.IsAlive) continue;
            var card = Instantiate(enemyCardPrefab, enemyCardContainer);
            card.Init(enemy);
        }
    }

    // ── 자원 갱신 ──────────────────────────────────────────────

    public void RefreshResources(int defense, int maxDefense, int stability, int erosion)
    {
        if (defenseText)   defenseText.text   = $"방어선 {defense}";
        if (stabilityText) stabilityText.text = $"안정도 {stability}";
        if (erosionText)   erosionText.text   = $"침식도 {erosion}";
        if (defenseBar)    defenseBar.value   = maxDefense > 0 ? (float)defense / maxDefense : 0f;
    }

    public void RefreshRound(int round, int maxRound)
    {
        if (roundText) roundText.text = $"라운드 {round} / {maxRound}";
    }

    // ── 이벤트 콜백 ────────────────────────────────────────────

    private void OnLaneUpdated(LaneState lane)
    {
        if (lane.laneId == _selectedLaneId)
            RefreshSelectedPanel();

        // 탭 레이블에 생존 적 수 표시
        int idx = _laneIds.IndexOf(lane.laneId);
        if (idx >= 0 && idx < laneTabLabels.Count && laneTabLabels[idx])
        {
            int enemyCount = lane.enemies.Count(e => e.IsAlive);
            laneTabLabels[idx].text = enemyCount > 0
                ? $"{lane.laneId} ▲{enemyCount}"
                : lane.laneId;
        }
    }

    private void AppendLog(string msg)
    {
        if (logText == null) return;
        logText.text = msg + "\n" + logText.text;
        // 최대 20줄 유지
        var lines = logText.text.Split('\n');
        if (lines.Length > 20)
            logText.text = string.Join("\n", lines[..20]);
    }
}
