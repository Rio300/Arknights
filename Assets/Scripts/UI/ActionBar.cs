using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 수동 입력 액션 바. 기본공격 / S1 / S2 / 궁극기 버튼과 AUTO 토글.
/// </summary>
public class ActionBar : MonoBehaviour
{
    [Header("버튼")]
    public Button              basicButton;
    public Button              skill1Button;
    public Button              skill2Button;
    public Button              ultButton;
    public Button              autoToggleButton;

    [Header("버튼 라벨")]
    public TextMeshProUGUI     basicLabel;
    public TextMeshProUGUI     skill1Label;
    public TextMeshProUGUI     skill2Label;
    public TextMeshProUGUI     ultLabel;
    public TextMeshProUGUI     autoLabel;

    [Header("궁극기 강조 (게이지 100%)")]
    public Image               ultHighlight;  // 금색 테두리/펄스

    [Header("쿨타임 오버레이")]
    public TextMeshProUGUI     skill1CdOverlay;
    public TextMeshProUGUI     skill2CdOverlay;

    private TurnManager  _turnManager;
    private AllyRuntime  _currentActor;

    // ── 초기화 ─────────────────────────────────────────────────

    public void Init(TurnManager turnManager)
    {
        _turnManager = turnManager;

        basicButton?.onClick .AddListener(OnBasic);
        skill1Button?.onClick.AddListener(OnSkill1);
        skill2Button?.onClick.AddListener(OnSkill2);
        ultButton?.onClick   .AddListener(OnUlt);
        autoToggleButton?.onClick.AddListener(OnAutoToggle);

        SetInteractable(false);
        RefreshAutoLabel();
    }

    // ── 턴 시작 시 호출 ────────────────────────────────────────

    public void OnActorTurnStart(AgentRuntime actor)
    {
        _currentActor = actor as AllyRuntime;

        // 적 턴이거나 AUTO ON이면 버튼 비활성
        bool manual = _currentActor != null && !_turnManager.AutoMode;
        SetInteractable(manual);

        if (_currentActor != null)
            RefreshButtons();
    }

    public void OnActorTurnEnd(AgentRuntime actor)
    {
        SetInteractable(false);
        _currentActor = null;
    }

    // ── 버튼 갱신 ──────────────────────────────────────────────

    public void RefreshButtons()
    {
        if (_currentActor == null) return;

        // 스킬명 표시
        if (skill1Label && _currentActor.skill1Data != null)
            skill1Label.text = _currentActor.skill1Data.skillName;
        if (skill2Label && _currentActor.skill2Data != null)
            skill2Label.text = _currentActor.skill2Data.skillName;
        if (ultLabel && _currentActor.skillUltData != null)
            ultLabel.text = _currentActor.skillUltData.skillName;

        // S1 쿨타임
        bool skill1Ready = _currentActor.skill1CdLeft <= 0;
        if (skill1Button) skill1Button.interactable = skill1Ready;
        if (skill1CdOverlay)
        {
            skill1CdOverlay.gameObject.SetActive(!skill1Ready);
            skill1CdOverlay.text = $"CD {_currentActor.skill1CdLeft}";
        }

        // S2 쿨타임
        bool skill2Ready = _currentActor.skill2CdLeft <= 0;
        if (skill2Button) skill2Button.interactable = skill2Ready;
        if (skill2CdOverlay)
        {
            skill2CdOverlay.gameObject.SetActive(!skill2Ready);
            skill2CdOverlay.text = $"CD {_currentActor.skill2CdLeft}";
        }

        // 궁극기 게이지 강조
        bool ultReady = _currentActor.skillGauge >= 100;
        if (ultHighlight) ultHighlight.gameObject.SetActive(ultReady);
        if (ultButton) ultButton.interactable = ultReady;
    }

    // ── 버튼 콜백 ──────────────────────────────────────────────

    private void OnBasic()
    {
        if (_currentActor == null || _turnManager.AutoMode) return;
        _turnManager.ExecuteManualAction(_currentActor, ActionType.Basic);
        SetInteractable(false);
    }

    private void OnSkill1()
    {
        if (_currentActor == null || _turnManager.AutoMode) return;
        if (_currentActor.skill1CdLeft > 0) return;
        _turnManager.ExecuteManualAction(_currentActor, ActionType.Skill1);
        SetInteractable(false);
    }

    private void OnSkill2()
    {
        if (_currentActor == null || _turnManager.AutoMode) return;
        if (_currentActor.skill2CdLeft > 0) return;
        _turnManager.ExecuteManualAction(_currentActor, ActionType.Skill2);
        SetInteractable(false);
    }

    private void OnUlt()
    {
        if (_currentActor == null || _turnManager.AutoMode) return;
        if (_currentActor.skillGauge < 100) return;
        _turnManager.ExecuteManualAction(_currentActor, ActionType.Ult);
        SetInteractable(false);
    }

    private void OnAutoToggle()
    {
        _turnManager.SetAutoMode(!_turnManager.AutoMode);
        RefreshAutoLabel();
        // AUTO ON 전환 시 현재 대기 중인 수동 턴 버튼 비활성
        if (_turnManager.AutoMode) SetInteractable(false);
    }

    // ── 유틸 ───────────────────────────────────────────────────

    private void SetInteractable(bool on)
    {
        if (basicButton)  basicButton.interactable  = on;
        if (skill1Button) skill1Button.interactable = on && (_currentActor?.skill1CdLeft <= 0 == true);
        if (skill2Button) skill2Button.interactable = on && (_currentActor?.skill2CdLeft <= 0 == true);
        if (ultButton)    ultButton.interactable    = on && (_currentActor?.skillGauge >= 100 == true);
    }

    private void RefreshAutoLabel()
    {
        if (autoLabel && _turnManager != null)
            autoLabel.text = _turnManager.AutoMode ? "AUTO ON" : "AUTO OFF";
    }
}
