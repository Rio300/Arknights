using System;
using System.Collections.Generic;
using UnityEngine;

namespace Prototype.SpriteCombat
{
    [RequireComponent(typeof(SpriteHealth))]
    public class SpriteEnemyController : MonoBehaviour
    {
        [SerializeField] float moveSpeed = 1.2f;

        WaypointPath path;
        int          waypointIndex;
        Animator     anim;
        SpriteHealth health;
        bool         dead;

        static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
        static readonly int HitTrigger  = Animator.StringToHash("Hit");
        static readonly int DieTrigger  = Animator.StringToHash("Die");

        // SpriteAgentController queries this instead of FindObjectsByType.
        public static readonly List<SpriteEnemyController> Active = new List<SpriteEnemyController>();

        public bool         IsAlive => !dead;
        public SpriteHealth Health  => health;

        public event Action OnReachedBase;

        void Awake()
        {
            anim   = GetComponent<Animator>();
            health = GetComponent<SpriteHealth>();
            health.OnDeath    += HandleDeath;
        health.OnDamaged  += HandleDamaged;
        }

        void OnEnable()  => Active.Add(this);
        void OnDisable() => Active.Remove(this);
        void OnDestroy() => Active.Remove(this);

        /// <summary>
        /// Called by SpriteCombatPrototypeController right after Instantiate.
        /// Places the enemy at WP0 and begins navigating toward WP1.
        /// </summary>
        public void Init(WaypointPath waypointPath)
        {
            path          = waypointPath;
            waypointIndex = 1;   // WP0 is spawn position; start moving toward WP1
            dead          = false;

            if (path != null && path.Count > 0)
                transform.position = path.GetPosition(0);
        }

        void Update()
        {
            if (dead || path == null) return;

            if (waypointIndex >= path.Count)
            {
                ReachBase();
                return;
            }

            Vector3 target   = path.GetPosition(waypointIndex);
            Vector3 toTarget = target - transform.position;

            if (toTarget.magnitude < 0.05f)
            {
                waypointIndex++;
                return;
            }

            transform.position = Vector3.MoveTowards(
                transform.position, target, moveSpeed * Time.deltaTime);

            if (toTarget.x != 0f)
            {
                Vector3 s = transform.localScale;
                s.x = toTarget.x < 0f ? -Mathf.Abs(s.x) : Mathf.Abs(s.x);
                transform.localScale = s;
            }

            if (anim) anim.SetBool(IsMovingHash, true);
        }

        void ReachBase()
        {
            dead = true;
            if (anim) anim.SetBool(IsMovingHash, false);
            gameObject.SetActive(false);
            OnReachedBase?.Invoke();
        }

        void HandleDamaged(float _)
        {
            if (!health.IsAlive) return;
            if (anim) anim.SetTrigger(HitTrigger);
        }

        void HandleDeath()
        {
            if (dead) return;
            dead = true;
            if (anim) anim.SetBool(IsMovingHash, false);
            if (anim) anim.SetTrigger(DieTrigger);
            Destroy(gameObject, 1.5f);
        }

        void OnGUI()
        {
            if (!health.IsAlive || Camera.main == null) return;

            Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 0.9f);
            if (screenPos.z < 0f) return;

            float sx = screenPos.x;
            float sy = Screen.height - screenPos.y;

            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize  = 13,
                alignment = TextAnchor.MiddleCenter
            };
            style.normal.textColor = Color.white;

            GUI.Label(new Rect(sx - 36f, sy - 13f, 72f, 26f),
                $"{Mathf.CeilToInt(health.Current)}/{health.Max:0}");
        }
    }
}
