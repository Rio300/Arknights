using System.Collections;
using UnityEngine;

namespace Prototype.SpriteCombat
{
    /// <summary>
    /// Seoha SD sprite controller. Stationary at deployment anchor.
    /// Scans for enemies in range, attacks on cooldown, plays animations.
    /// </summary>
    public class SpriteAgentController : MonoBehaviour
    {
        [Header("Combat")]
        [SerializeField] float searchRange    = 4f;
        [SerializeField] float attackCooldown = 1.2f;
        [SerializeField] float attackDamage   = 25f;
        // Seconds from attack trigger to the frame damage is applied.
        [SerializeField] float attackHitDelay = 0.35f;

        Animator anim;
        bool     isAttacking;

        static readonly int IsMovingHash  = Animator.StringToHash("IsMoving");
        static readonly int AttackTrigger = Animator.StringToHash("Attack");

        void Awake()
        {
            anim = GetComponent<Animator>();
            if (anim) anim.SetBool(IsMovingHash, false);
        }

        void Update()
        {
            if (isAttacking) return;

            SpriteEnemyController target = FindNearestEnemy();
            if (target != null)
                StartCoroutine(AttackRoutine(target));
        }

        SpriteEnemyController FindNearestEnemy()
        {
            SpriteEnemyController nearest = null;
            float minDist = searchRange;

            foreach (var e in SpriteEnemyController.Active)
            {
                if (e == null || !e.IsAlive) continue;
                float dist = Vector3.Distance(transform.position, e.transform.position);
                if (dist <= minDist)
                {
                    minDist = dist;
                    nearest = e;
                }
            }
            return nearest;
        }

        IEnumerator AttackRoutine(SpriteEnemyController target)
        {
            isAttacking = true;
            if (anim) anim.SetTrigger(AttackTrigger);
            Debug.Log($"[Seoha] Attack → {target.name}  (Active enemies: {SpriteEnemyController.Active.Count})");

            yield return new WaitForSeconds(attackHitDelay);
            if (target != null && target.IsAlive)
            {
                target.Health.TakeDamage(attackDamage);
                Debug.Log($"[Seoha] Damage {attackDamage}  HP left: {target.Health.Current}");
            }

            yield return new WaitForSeconds(attackCooldown - attackHitDelay);
            isAttacking = false;
        }

        // Always-visible search range gizmo (green tint).
        void OnDrawGizmos()
        {
            Gizmos.color = new Color(0f, 1f, 0.4f, 0.08f);
            Gizmos.DrawSphere(transform.position, searchRange);
            Gizmos.color = new Color(0f, 1f, 0.4f, 0.5f);
            Gizmos.DrawWireSphere(transform.position, searchRange);
        }
    }
}
