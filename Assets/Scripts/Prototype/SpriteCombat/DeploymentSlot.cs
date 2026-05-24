using System.Collections.Generic;
using UnityEngine;

namespace Prototype.SpriteCombat
{
    public enum SlotType { Melee, Ranged, Hybrid }

    [RequireComponent(typeof(BoxCollider2D))]
    public class DeploymentSlot : MonoBehaviour
    {
        static readonly Color MeleeEmpty       = new Color(1f,    0.55f, 0.10f, 0.60f);
        static readonly Color MeleeHighlight   = new Color(1f,    0.80f, 0.30f, 0.90f);
        static readonly Color RangedEmpty      = new Color(0.20f, 0.60f, 1f,   0.60f);
        static readonly Color RangedHighlight  = new Color(0.40f, 0.85f, 1f,   0.90f);
        static readonly Color HybridEmpty      = new Color(0.65f, 0.35f, 1f,   0.60f);
        static readonly Color HybridHighlight  = new Color(0.80f, 0.55f, 1f,   0.90f);
        static readonly Color Occupied         = new Color(0.30f, 1f,   0.40f, 0.70f);

        [SerializeField] SlotType   slotType    = SlotType.Melee;
        [SerializeField] GameObject _agentPrefab;   // SceneSetup 호환용. 카드 시스템에서 미사용

        SpriteRenderer        _visual;
        SpriteAgentController _agent;

        public static readonly List<DeploymentSlot> All = new List<DeploymentSlot>();

        public SlotType               Kind        => slotType;
        public bool                   IsOccupied  => _agent != null;
        public SpriteAgentController  Agent       => _agent;
        public bool                   Highlighted { get; set; }

        void Awake()     => _visual = GetComponent<SpriteRenderer>();
        void OnEnable()  => All.Add(this);
        void OnDisable() => All.Remove(this);

        void Update()
        {
            if (_visual == null) return;
            if (IsOccupied)
            {
                _visual.color = Occupied;
            }
            else if (Highlighted)
            {
                Color a = slotType == SlotType.Melee ? MeleeEmpty    : slotType == SlotType.Ranged ? RangedEmpty    : HybridEmpty;
                Color b = slotType == SlotType.Melee ? MeleeHighlight : slotType == SlotType.Ranged ? RangedHighlight : HybridHighlight;
                _visual.color = Color.Lerp(a, b, Mathf.PingPong(Time.time * 2.5f, 1f));
            }
            else
            {
                _visual.color = slotType == SlotType.Melee ? MeleeEmpty : slotType == SlotType.Ranged ? RangedEmpty : HybridEmpty;
            }
        }

        public void PlaceAgent(SpriteAgentController agent)
        {
            _agent = agent;
            agent.transform.position = transform.position;
            if (agent.Health != null)
                agent.Health.OnDeath += ClearOnAgentDeath;
        }

        void ClearOnAgentDeath() => _agent = null;

        public void RemoveAgent()
        {
            if (_agent == null) return;
            var a = _agent;
            _agent = null;
            if (a.Health != null) a.Health.OnDeath -= ClearOnAgentDeath;
            Destroy(a.gameObject);
        }

        void OnDrawGizmos()
        {
            Color outline = IsOccupied
                ? new Color(0.3f, 1f,    0.4f,  0.9f)
                : slotType == SlotType.Melee
                    ? new Color(1f,   0.55f, 0.1f,  0.9f)
                    : slotType == SlotType.Ranged
                        ? new Color(0.2f, 0.6f,  1f,   0.9f)
                        : new Color(0.7f, 0.4f,  1f,   0.9f);

            Gizmos.color = outline;
            float   s = 0.52f;
            Vector3 p = transform.position;
            Gizmos.DrawLine(p + Vector3.up    * s, p + Vector3.right * s);
            Gizmos.DrawLine(p + Vector3.right * s, p + Vector3.down  * s);
            Gizmos.DrawLine(p + Vector3.down  * s, p + Vector3.left  * s);
            Gizmos.DrawLine(p + Vector3.left  * s, p + Vector3.up    * s);
        }
    }
}
