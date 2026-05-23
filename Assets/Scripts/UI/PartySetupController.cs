using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 라인 디펜스 파티 편성 화면.
/// 전열 4슬롯 / 후열 4슬롯, 구역(A/B/C) 지정 후 전투 씬으로 전달.
/// </summary>
public class PartySetupController : MonoBehaviour
{
    private const int MAX_PARTY  = 8;
    private const int ROW_SIZE   = 4; // 전열/후열 각 4슬롯

    [Header("데이터")]
    public List<AgentData> allAgents = new();  // 전체 요원 풀
    public List<SkillData> allSkills = new();  // 전체 스킬 풀
    public StageData       stage;

    [Header("요원 목록 패널")]
    public Transform       agentListContainer; // 요원 선택 카드 부모
    public AgentSelectCard agentSelectCardPrefab;

    [Header("파티 슬롯 (전열 4 / 후열 4)")]
    public List<PartySlotUI> frontSlots = new(); // 4개
    public List<PartySlotUI> backSlots  = new(); // 4개

    [Header("구역 지정 (파티 슬롯과 동수)")]
    public List<TMP_Dropdown> laneDropdowns = new(); // 전열4+후열4 = 8개

    [Header("UI")]
    public TextMeshProUGUI partyCountText;
    public Button          startBattleButton;
    public TextMeshProUGUI startButtonLabel;

    // 현재 파티 목록
    private List<PartyEntry> _party = new();

    // ── 초기화 ─────────────────────────────────────────────────

    private void Start()
    {
        RebuildView();
    }

    public void RebuildView()
    {
        BuildAgentList();
        RefreshSlots();
        startBattleButton?.onClick.RemoveListener(OnStartBattle);
        startBattleButton?.onClick.AddListener(OnStartBattle);
    }

    // ── 요원 목록 생성 ──────────────────────────────────────────

    private void BuildAgentList()
    {
        if (agentListContainer == null || agentSelectCardPrefab == null) return;

        foreach (Transform child in agentListContainer)
            Destroy(child.gameObject);

        foreach (var data in allAgents)
        {
            if (!data.modeLineDefense) continue;

            var card = Instantiate(agentSelectCardPrefab, agentListContainer);
            card.Init(data, OnAgentCardClicked);
        }
    }

    // ── 요원 선택/해제 ──────────────────────────────────────────

    private void OnAgentCardClicked(AgentData data)
    {
        var existing = _party.FirstOrDefault(e => e.data == data);

        if (existing != null)
        {
            // 이미 편성됨 → 해제
            _party.Remove(existing);
        }
        else
        {
            if (_party.Count >= MAX_PARTY) return;

            // 전열이 아직 비어있으면 전열, 아니면 후열
            int frontCount = _party.Count(e => e.row == "front");
            string row = frontCount < ROW_SIZE ? "front" : "back";

            _party.Add(new PartyEntry
            {
                data   = data,
                row    = row,
                laneId = "A",
            });
        }

        RefreshSlots();
        RefreshAgentListState();
    }

    // ── 슬롯 UI 갱신 ───────────────────────────────────────────

    private void RefreshSlots()
    {
        var frontParty = _party.Where(e => e.row == "front").ToList();
        var backParty  = _party.Where(e => e.row == "back").ToList();

        for (int i = 0; i < ROW_SIZE; i++)
        {
            var entry = i < frontParty.Count ? frontParty[i] : null;
            if (i < frontSlots.Count)
                frontSlots[i].Set(entry, "전", OnSlotRemove);
        }

        for (int i = 0; i < ROW_SIZE; i++)
        {
            var entry = i < backParty.Count ? backParty[i] : null;
            if (i < backSlots.Count)
                backSlots[i].Set(entry, "후", OnSlotRemove);
        }

        // 구역 드롭다운 동기화
        RefreshLaneDropdowns();

        // 파티 카운트
        if (partyCountText)
            partyCountText.text = $"{_party.Count} / {MAX_PARTY}";

        // 시작 버튼 활성
        if (startBattleButton)
            startBattleButton.interactable = _party.Count > 0;
    }

    private void RefreshLaneDropdowns()
    {
        var allSlots = _party.ToList(); // 전열 먼저, 후열 나중
        var front = allSlots.Where(e => e.row == "front").ToList();
        var back  = allSlots.Where(e => e.row == "back").ToList();
        var ordered = front.Concat(back).ToList();

        for (int i = 0; i < laneDropdowns.Count; i++)
        {
            if (laneDropdowns[i] == null) continue;

            if (i < ordered.Count)
            {
                laneDropdowns[i].gameObject.SetActive(true);
                int idx = i; // 클로저용
                laneDropdowns[i].onValueChanged.RemoveAllListeners();
                laneDropdowns[i].onValueChanged.AddListener(val =>
                {
                    string[] laneIds = { "A", "B", "C" };
                    if (idx < ordered.Count)
                        ordered[idx].laneId = laneIds[Mathf.Clamp(val, 0, 2)];
                });
            }
            else
            {
                laneDropdowns[i].gameObject.SetActive(false);
            }
        }
    }

    private void RefreshAgentListState()
    {
        var cards = agentListContainer
            .GetComponentsInChildren<AgentSelectCard>(true);

        foreach (var card in cards)
        {
            bool inParty = _party.Any(e => e.data == card.Data);
            bool full    = !inParty && _party.Count >= MAX_PARTY;
            card.SetState(inParty, full);
        }
    }

    private void OnSlotRemove(PartyEntry entry)
    {
        _party.Remove(entry);
        RefreshSlots();
        RefreshAgentListState();
    }

    // ── 전투 시작 ──────────────────────────────────────────────

    private void OnStartBattle()
    {
        if (_party.Count == 0) return;

        GameManager.Instance.StartLinDefenseBattle(
            agents : _party.Select(e => e.data).ToList(),
            rows   : _party.Select(e => e.row).ToList(),
            lanes  : _party.Select(e => e.laneId).ToList(),
            skills : allSkills,
            stage  : stage
        );
    }
}
