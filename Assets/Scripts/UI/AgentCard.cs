using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 전투 중 캐릭터 카드 1장. HP바, 감응바, 스킬 게이지, CD를 표시한다.
/// </summary>
public class AgentCard : MonoBehaviour
{
    [Header("초상화")]
    public Image     portrait;

    [Header("HP")]
    public Slider    hpBar;
    public TextMeshProUGUI hpText;

    [Header("스킬 게이지")]
    public Slider    gaugeBar;
    public TextMeshProUGUI gaugeText;

    [Header("심연 감응")]
    public Slider    syncBar;
    public Image     syncFill;       // 색상 변경용
    public TextMeshProUGUI syncLabel; // 냉정/공명/침식/폭발

    [Header("쿨타임")]
    public TextMeshProUGUI cdText;

    [Header("이름/역할")]
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI roleText;

    [Header("상태 오버레이")]
    public GameObject deadOverlay;
    public GameObject turnHighlight;

    // 색상 상수
    private static readonly Color COL_COLD      = new Color(0.4f, 0.7f, 1.0f);
    private static readonly Color COL_RESONANCE = new Color(0.2f, 0.9f, 0.9f);
    private static readonly Color COL_ERODE     = new Color(1.0f, 0.5f, 0.1f);
    private static readonly Color COL_EXPLODE   = Color.white;

    private AllyRuntime _unit;

    // ── 초기화 ─────────────────────────────────────────────────

    public void Init(AllyRuntime unit)
    {
        _unit = unit;

        if (nameText) nameText.text = unit.agentName;
        if (roleText)  roleText.text = unit.data.role;
        if (portrait && unit.data.portrait)
            portrait.sprite = unit.data.portrait;

        Refresh();
    }

    // ── 갱신 (매 턴 호출) ──────────────────────────────────────

    public void Refresh()
    {
        if (_unit == null) return;

        RefreshHp();
        RefreshGauge();
        RefreshSync();
        RefreshCd();

        if (deadOverlay) deadOverlay.SetActive(!_unit.IsAlive);
    }

    public void SetTurnHighlight(bool on)
    {
        if (turnHighlight) turnHighlight.SetActive(on);
    }

    // ── 내부 ───────────────────────────────────────────────────

    private void RefreshHp()
    {
        if (hpBar)
        {
            hpBar.value = _unit.HpRatio;
        }
        if (hpText)
        {
            int shieldVal = _unit.shield > 0 ? _unit.shield : 0;
            hpText.text = shieldVal > 0
                ? $"{_unit.currentHp}/{_unit.maxHp} (+{shieldVal})"
                : $"{_unit.currentHp}/{_unit.maxHp}";
        }
    }

    private void RefreshGauge()
    {
        if (gaugeBar)  gaugeBar.value  = _unit.skillGauge / 100f;
        if (gaugeText) gaugeText.text  = $"{_unit.skillGauge}";
    }

    private void RefreshSync()
    {
        if (syncBar) syncBar.value = _unit.syncLevel / 100f;

        var zone = GameConstants.GetSyncZone(_unit.syncLevel);
        Color col = zone switch
        {
            SyncZone.Cold      => COL_COLD,
            SyncZone.Resonance => COL_RESONANCE,
            SyncZone.Erode     => COL_ERODE,
            SyncZone.Explode   => COL_EXPLODE,
            _                  => COL_COLD,
        };

        if (syncFill)  syncFill.color   = col;
        if (syncLabel) syncLabel.text   = zone switch
        {
            SyncZone.Cold      => "냉정",
            SyncZone.Resonance => "공명",
            SyncZone.Erode     => "침식",
            SyncZone.Explode   => "폭발",
            _                  => "",
        };
    }

    private void RefreshCd()
    {
        if (cdText)
        {
            cdText.text = _unit.skill1CdLeft > 0 ? $"CD {_unit.skill1CdLeft}" : "";
        }
    }
}
