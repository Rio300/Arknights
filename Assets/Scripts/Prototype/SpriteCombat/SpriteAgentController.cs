using System.Collections;
using UnityEngine;

namespace Prototype.SpriteCombat
{
    public class SpriteAgentController : MonoBehaviour
    {
        [Header("Combat")]
        [SerializeField] float searchRange    = 4f;    // 탐지 범위
        [SerializeField] float engageRange    = 1.5f;  // 이 거리 이하면 정지 후 공격
        [SerializeField] float attackCooldown = 1.2f;
        [SerializeField] float attackDamage   = 25f;
        [SerializeField] float attackHitDelay = 0.35f;

        [Header("Movement")]
        [SerializeField] float moveSpeed  = 2f;
        [SerializeField] float maxAdvance = 2f;  // 슬롯에서 최대 전진 거리

        [Header("Facing")]
        [Tooltip("스프라이트 원본이 오른쪽을 향할 때 true, 왼쪽을 향할 때 false")]
        [SerializeField] bool spriteDefaultFacingRight = false;

        enum AgentState { Idle, Chasing, Attacking, Returning }

        AgentState   _state;
        Vector3      _anchor;
        bool         _attackRunning;
        Animator     anim;

        static readonly int IsMovingHash  = Animator.StringToHash("IsMoving");
        static readonly int AttackTrigger = Animator.StringToHash("Attack");

        void Awake()
        {
            anim    = GetComponent<Animator>();
            _anchor = transform.position;
            if (anim) anim.SetBool(IsMovingHash, false);
        }

        void Update()
        {
            switch (_state)
            {
                case AgentState.Idle:      UpdateIdle();      break;
                case AgentState.Chasing:   UpdateChasing();   break;
                case AgentState.Attacking: UpdateAttacking(); break;
                case AgentState.Returning: UpdateReturning(); break;
            }
        }

        // ── 상태별 Update ────────────────────────────────────────────────────

        void UpdateIdle()
        {
            if (FindNearestEnemy() != null)
                TransitionTo(AgentState.Chasing);
        }

        void UpdateChasing()
        {
            var target = FindNearestEnemy();
            if (target == null) { TransitionTo(AgentState.Returning); return; }

            float distToTarget   = Mathf.Abs(transform.position.x - target.transform.position.x);
            float distFromAnchor = Mathf.Abs(transform.position.x - _anchor.x);

            // 교전 거리 도달 or 최대 전진 거리 도달 → 공격
            if (distToTarget <= engageRange || distFromAnchor >= maxAdvance)
            {
                TransitionTo(AgentState.Attacking);
                return;
            }

            // X축 방향으로만 이동 (Y 고정)
            float xDir = target.transform.position.x - transform.position.x;
            transform.position += new Vector3(Mathf.Sign(xDir) * moveSpeed * Time.deltaTime, 0f, 0f);
            FaceDirection(xDir);
        }

        void UpdateAttacking()
        {
            if (_attackRunning) return;

            var target = FindNearestEnemy();
            if (target == null) { TransitionTo(AgentState.Returning); return; }

            StartCoroutine(AttackRoutine(target));
        }

        void UpdateReturning()
        {
            float xDiff = _anchor.x - transform.position.x;
            if (Mathf.Abs(xDiff) < 0.05f)
            {
                transform.position = _anchor;
                TransitionTo(AgentState.Idle);
                return;
            }

            transform.position += new Vector3(Mathf.Sign(xDiff) * moveSpeed * Time.deltaTime, 0f, 0f);
            FaceDirection(xDiff);

            // 복귀 중 적 탐지되면 다시 추격
            if (FindNearestEnemy() != null)
                TransitionTo(AgentState.Chasing);
        }

        // ── 공격 코루틴 ───────────────────────────────────────────────────────

        IEnumerator AttackRoutine(SpriteEnemyController target)
        {
            _attackRunning = true;
            FaceDirection(target.transform.position.x - transform.position.x);
            if (anim) anim.SetTrigger(AttackTrigger);

            yield return new WaitForSeconds(attackHitDelay);
            if (target != null && target.IsAlive)
            {
                var stress = GetComponent<SpriteAgentStress>();
                float dmg  = attackDamage * (stress != null ? stress.DamageMultiplier : 1f);
                target.Health.TakeDamage(dmg);
                if (stress != null && !target.IsAlive)
                    stress.OnKill();
            }

            yield return new WaitForSeconds(attackCooldown - attackHitDelay);
            _attackRunning = false;
        }

        // ── 유틸 ─────────────────────────────────────────────────────────────

        void TransitionTo(AgentState next)
        {
            _state = next;
            bool moving = next == AgentState.Chasing || next == AgentState.Returning;
            if (anim) anim.SetBool(IsMovingHash, moving);
        }

        SpriteEnemyController FindNearestEnemy()
        {
            SpriteEnemyController nearest = null;
            float minDist = searchRange;

            foreach (var e in SpriteEnemyController.Active)
            {
                if (e == null || !e.IsAlive) continue;
                float dist = Vector3.Distance(transform.position, e.transform.position);
                if (dist < minDist) { minDist = dist; nearest = e; }
            }
            return nearest;
        }

        void FaceDirection(float xDir)
        {
            if (Mathf.Abs(xDir) < 0.01f) return;
            bool goingRight = xDir > 0f;
            float sign = (goingRight == spriteDefaultFacingRight) ? 1f : -1f;
            Vector3 s = transform.localScale;
            s.x = sign;
            transform.localScale = s;
        }

        void OnDrawGizmos()
        {
            Vector3 center = Application.isPlaying ? _anchor : transform.position;

            Gizmos.color = new Color(0f, 1f, 0.4f, 0.08f);
            Gizmos.DrawSphere(transform.position, searchRange);
            Gizmos.color = new Color(0f, 1f, 0.4f, 0.5f);
            Gizmos.DrawWireSphere(transform.position, searchRange);

            // 최대 전진 거리 (주황)
            Gizmos.color = new Color(1f, 0.6f, 0f, 0.5f);
            Gizmos.DrawLine(center + Vector3.left  * maxAdvance,
                            center + Vector3.right * maxAdvance);

            // 교전 거리 (빨강)
            Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.5f);
            Gizmos.DrawWireSphere(transform.position, engageRange);
        }
    }
}
