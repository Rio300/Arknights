using UnityEngine;

namespace Prototype.SpriteCombat
{
    /// <summary>
    /// A single deployment tile. Click (via Physics2D from controller) to place/remove an agent.
    /// Requires a BoxCollider2D for click hit-testing.
    /// Optionally holds a SpriteRenderer on the same GameObject for in-Game-view visibility.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class DeploymentSlot : MonoBehaviour
    {
        static readonly Color ColorEmpty    = new Color(1f,  0.85f, 0f,  0.55f);
        static readonly Color ColorOccupied = new Color(0.3f, 1f,  0.4f, 0.70f);

        [SerializeField] GameObject _agentPrefab;   // set per-slot in Inspector or via SceneSetup

        SpriteRenderer        _visual;
        SpriteAgentController _agent;

        public GameObject            AgentPrefab => _agentPrefab;
        public bool                  IsOccupied  => _agent != null;
        public SpriteAgentController Agent       => _agent;

        void Awake() => _visual = GetComponent<SpriteRenderer>();

        void Update()
        {
            if (_visual != null)
                _visual.color = IsOccupied ? ColorOccupied : ColorEmpty;
        }

        public void PlaceAgent(SpriteAgentController agent)
        {
            _agent = agent;
            agent.transform.position = transform.position;
        }

        public void RemoveAgent()
        {
            if (_agent == null) return;
            Destroy(_agent.gameObject);
            _agent = null;
        }

        void OnDrawGizmos()
        {
            Color outline = IsOccupied
                ? new Color(0.3f, 1f,  0.4f, 0.9f)
                : new Color(1f,  0.85f, 0f,  0.8f);

            Gizmos.color  = outline;
            float   s     = 0.52f;
            Vector3 p     = transform.position;
            Gizmos.DrawLine(p + Vector3.up * s,    p + Vector3.right * s);
            Gizmos.DrawLine(p + Vector3.right * s, p + Vector3.down * s);
            Gizmos.DrawLine(p + Vector3.down * s,  p + Vector3.left * s);
            Gizmos.DrawLine(p + Vector3.left * s,  p + Vector3.up * s);
        }
    }
}
