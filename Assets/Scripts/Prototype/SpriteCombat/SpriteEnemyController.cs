using System;
using System.Collections.Generic;
using UnityEngine;

namespace Prototype.SpriteCombat
{
    [RequireComponent(typeof(SpriteHealth))]
    public class SpriteEnemyController : MonoBehaviour
    {
        float moveSpeed    = 1.2f;
        float blockRadius  = 1.8f;
        float attackDamage = 10f;
        float attackCooldown = 1.5f;

        WaypointPath path;
        int          waypointIndex;
        Animator     anim;
        SpriteHealth health;
        bool         dead;

        bool                  _blocked;
        SpriteAgentController _blocker;
        float                 _attackTimer;

        static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
        static readonly int HitTrigger   = Animator.StringToHash("Hit");
        static readonly int DieTrigger   = Animator.StringToHash("Die");

        public static readonly List<SpriteEnemyController> Active = new List<SpriteEnemyController>();

        public bool         IsAlive => !dead;
        public SpriteHealth Health  => health;

        public event Action OnReachedBase;

        void Awake()
        {
            anim   = GetComponent<Animator>();
            health = GetComponent<SpriteHealth>();
            health.OnDeath   += HandleDeath;
            health.OnDamaged += HandleDamaged;
        }

        void OnEnable()  => Active.Add(this);
        void OnDisable() => Active.Remove(this);
        void OnDestroy() => Active.Remove(this);

        public void Init(WaypointPath waypointPath, EnemyData data)
        {
            path          = waypointPath;
            waypointIndex = 1;
            dead          = false;

            moveSpeed     = data.moveSpeed;
            blockRadius   = data.blockRadius;
            attackDamage  = data.attackDamage;
            attackCooldown = data.attackCooldown;
            health.Init(data.maxHp);

            if (path != null && path.Count > 0)
                transform.position = path.GetPosition(0);
        }

        void Update()
        {
            if (dead || path == null) return;

            if (!_blocked)
                CheckForBlocker();

            if (_blocked)
            {
                TryAttackBlocker();
                if (anim) anim.SetBool(IsMovingHash, false);
                return;
            }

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

        void CheckForBlocker()
        {
            foreach (var slot in DeploymentSlot.All)
            {
                if (slot.Kind != SlotType.Melee || !slot.IsOccupied) continue;
                float dist = Vector3.Distance(transform.position, slot.Agent.transform.position);
                if (dist < blockRadius)
                {
                    _blocked = true;
                    _blocker = slot.Agent;
                    return;
                }
            }
        }

        void TryAttackBlocker()
        {
            if (_blocker == null || !_blocker.IsAlive)
            {
                _blocked = false;
                _blocker = null;
                return;
            }

            FaceToward(_blocker.transform.position);

            _attackTimer -= Time.deltaTime;
            if (_attackTimer <= 0f)
            {
                _attackTimer = attackCooldown;
                _blocker.Health?.TakeDamage(attackDamage);
            }
        }

        void FaceToward(Vector3 target)
        {
            float dir = target.x - transform.position.x;
            if (Mathf.Abs(dir) < 0.01f) return;
            Vector3 s = transform.localScale;
            s.x = dir < 0f ? -Mathf.Abs(s.x) : Mathf.Abs(s.x);
            transform.localScale = s;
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
                alignment = TextAnchor.MiddleCenter,
            };
            style.normal.textColor = Color.white;
            GUI.Label(new Rect(sx - 36f, sy - 13f, 72f, 26f),
                $"{Mathf.CeilToInt(health.Current)}/{health.Max:0}");
        }
    }
}
