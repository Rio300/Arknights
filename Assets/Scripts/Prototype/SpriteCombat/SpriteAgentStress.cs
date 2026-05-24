using UnityEngine;

namespace Prototype.SpriteCombat
{
    /// <summary>
    /// 심연 감응 게이지 (잠식 시스템) 프로토타입
    ///
    /// 구간:
    ///   0 ~33  냉정  — 정상
    ///  34 ~66  공명  — 강화 (공격력 +20%)
    ///  67 ~99  침식  — 불안정 (공격력 -20%)
    ///   100    폭발  — 캐릭터별 패시브 발동 후 25로 초기화
    ///
    /// 증가: 반경 내 적 생존 시 틱마다 (거리 반비례 × 수 비례)
    /// 감소: 적 처치 시
    /// </summary>
    public class SpriteAgentStress : MonoBehaviour
    {
        [Header("Gauge")]
        [SerializeField] float startValue = 25f;
        [SerializeField, Range(0f, 100f)] float currentValue;

        [Header("Pressure (증가)")]
        [SerializeField] float pressureRadius        = 6f;   // 압박 감지 반경
        [SerializeField] float pressurePerEnemyPerSec = 3f;  // 적 1명 근접 시 초당 증가량
        [SerializeField] float hitPressure           = 0f;   // 피격 시 증가 (에이전트 HP 시스템 추가 시 사용)

        [Header("Relief (감소)")]
        [SerializeField] float killRelief = 6f;              // 적 처치 시 감소량

        // ── 외부 참조 ──────────────────────────────────────────────────────────

        public enum Zone { Cold, Resonance, Erosion }

        public float Value       => currentValue;
        public Zone  CurrentZone => currentValue < 34f ? Zone.Cold :
                                    currentValue < 67f ? Zone.Resonance : Zone.Erosion;

        /// SpriteAgentController가 데미지 계산 시 참조
        public float DamageMultiplier => CurrentZone switch
        {
            Zone.Resonance => 1.2f,
            Zone.Erosion   => 0.8f,
            _              => 1.0f,
        };

        // ── 내부 ───────────────────────────────────────────────────────────────

        Zone _prevZone;

        void Start()
        {
            currentValue = startValue;
            _prevZone    = CurrentZone;
        }

        void Update()
        {
            float pressure = 0f;

            foreach (var e in SpriteEnemyController.Active)
            {
                if (e == null || !e.IsAlive) continue;
                float dist = Vector3.Distance(transform.position, e.transform.position);
                if (dist <= pressureRadius)
                {
                    // 가까울수록 압박 강함 (선형 반비례)
                    float proximity = 1f - (dist / pressureRadius);
                    pressure += pressurePerEnemyPerSec * proximity;
                }
            }

            currentValue = Mathf.Clamp(currentValue + pressure * Time.deltaTime, 0f, 100f);

            // 구간 전환 로그
            Zone zone = CurrentZone;
            if (zone != _prevZone)
            {
                Debug.Log($"[심연감응] {gameObject.name} → {zone} ({currentValue:F0})");
                _prevZone = zone;
            }

            // 100 폭발
            if (currentValue >= 100f)
                Explode();
        }

        // ── 외부 이벤트 ────────────────────────────────────────────────────────

        public void OnKill()
        {
            currentValue = Mathf.Max(0f, currentValue - killRelief);
        }

        public void OnHit()
        {
            currentValue = Mathf.Min(100f, currentValue + hitPressure);
        }

        // ── 내부 로직 ──────────────────────────────────────────────────────────

        void Explode()
        {
            Debug.Log($"[심연감응] {gameObject.name} 폭발 → 25 초기화 (zone: {CurrentZone})");
            // TODO: 캐릭터별 폭발 패시브 연출
            currentValue = 25f;
            _prevZone    = CurrentZone;
        }

        // ── HUD ────────────────────────────────────────────────────────────────

        void OnGUI()
        {
            if (Camera.main == null) return;
            Vector3 sp = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 1.3f);
            if (sp.z < 0f) return;

            const float barW = 56f, barH = 7f;
            float x = sp.x - barW * 0.5f;
            float y = Screen.height - sp.y - barH;

            // 배경
            GUI.color = new Color(0f, 0f, 0f, 0.65f);
            GUI.DrawTexture(new Rect(x - 1, y - 1, barW + 2, barH + 2), Texture2D.whiteTexture);

            // 게이지 색
            Color barColor;
            if (CurrentZone == Zone.Cold)           barColor = new Color(0.35f, 0.55f, 1.00f);
            else if (CurrentZone == Zone.Resonance) barColor = new Color(0.30f, 1.00f, 0.45f);
            else                                    barColor = new Color(1.00f, 0.25f, 0.25f);

            GUI.color = barColor;
            GUI.DrawTexture(new Rect(x, y, barW * (currentValue / 100f), barH), Texture2D.whiteTexture);

            // 수치 텍스트
            GUI.color = Color.white;
            var style = new GUIStyle(GUI.skin.label) { fontSize = 10, alignment = TextAnchor.MiddleCenter };
            style.normal.textColor = Color.white;
            GUI.Label(new Rect(x, y - 13f, barW, 14f), $"{CurrentZone} {currentValue:F0}", style);

            GUI.color = Color.white;
        }
    }
}
