using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Prototype.SpriteCombat
{
    public class SpriteAgentController : MonoBehaviour
    {
        float searchRange             = 4f;
        float attackCooldown          = 1.2f;
        float attackDamage            = 25f;
        float attackHitDelay          = 0.35f;
        bool  spriteDefaultFacingRight = false;

        public int         DeployedCardIndex { get; set; } = -1;
        public bool        IsAlive           => !_isDead;
        public SpriteHealth Health           => _health;
        public AgentData   Data              => _data;

        // 심연 감응 / 스킬 상태
        public float SyncGauge    => _syncGauge;
        public bool  UltReady     => _syncGauge >= 100f;
        public bool  HasSkills    => _data != null && _data.skill0Name.Length > 0;
        public float Skill0CdLeft => _skill0CdLeft;
        public float Skill1CdLeft => _skill1CdLeft;

        AgentData    _data;
        float        _syncGauge;
        float        _skill0CdLeft;
        float        _skill1CdLeft;

        Animator     anim;
        bool         isAttacking;
        SpriteHealth _health;
        bool         _isDead;

        static readonly int IsMovingHash  = Animator.StringToHash("IsMoving");
        static readonly int AttackTrigger = Animator.StringToHash("Attack");
        static readonly int Skill0Trigger = Animator.StringToHash("Skill0");
        static readonly int Skill1Trigger = Animator.StringToHash("Skill1");
        static readonly int UltTrigger    = Animator.StringToHash("Ultimate");
        static readonly int DieTrigger    = Animator.StringToHash("Die");

        void Awake()
        {
            anim = GetComponent<Animator>();
            if (anim) anim.SetBool(IsMovingHash, false);
        }

        public void SetData(AgentData data)
        {
            _data                    = data;
            searchRange              = data.searchRange;
            attackCooldown           = data.attackCooldown;
            attackDamage             = data.attackDamage;
            attackHitDelay           = data.attackHitDelay;
            spriteDefaultFacingRight = data.spriteDefaultFacingRight;
        }

        public void SetHealth(SpriteHealth h)
        {
            _health = h;
            _health.OnDeath += Die;
        }

        void Die()
        {
            _isDead = true;
            if (anim) anim.SetTrigger(DieTrigger);
            Destroy(gameObject, 1.2f);
        }

        void Update()
        {
            if (_skill0CdLeft > 0f) _skill0CdLeft = Mathf.Max(0f, _skill0CdLeft - Time.deltaTime);
            if (_skill1CdLeft > 0f) _skill1CdLeft = Mathf.Max(0f, _skill1CdLeft - Time.deltaTime);

            if (isAttacking || _isDead) return;

            SpriteEnemyController target = FindNearestEnemy();
            if (target != null)
                StartCoroutine(AttackRoutine(target));
        }

        // ── 자동 기본공격 ────────────────────────────────────────────────────

        SpriteEnemyController FindNearestEnemy()
        {
            SpriteEnemyController nearest = null;
            float minDist = searchRange;

            foreach (var e in SpriteEnemyController.Active)
            {
                if (e == null || !e.IsAlive) continue;
                float dist = Vector3.Distance(transform.position, e.transform.position);
                if (dist <= minDist) { minDist = dist; nearest = e; }
            }
            return nearest;
        }

        void FaceTarget(Vector3 targetPos)
        {
            float dir = targetPos.x - transform.position.x;
            if (Mathf.Abs(dir) < 0.01f) return;

            bool  shouldFaceRight = dir > 0f;
            float sign = (shouldFaceRight == spriteDefaultFacingRight) ? 1f : -1f;
            Vector3 s = transform.localScale;
            s.x = sign;
            transform.localScale = s;
        }

        IEnumerator AttackRoutine(SpriteEnemyController target)
        {
            isAttacking = true;
            FaceTarget(target.transform.position);
            if (anim) anim.SetTrigger(AttackTrigger);

            yield return new WaitForSeconds(attackHitDelay);
            if (_isDead) { isAttacking = false; yield break; }

            if (target != null && target.IsAlive)
            {
                float dmg = attackDamage * GetSyncMult();
                target.Health.TakeDamage(dmg);
                GainGauge(_data != null ? _data.gaugePerAttack : 0f);
            }

            yield return new WaitForSeconds(attackCooldown - attackHitDelay);
            isAttacking = false;
        }

        // ── 심연 감응 게이지 ─────────────────────────────────────────────────

        void GainGauge(float amount) =>
            _syncGauge = Mathf.Min(100f, _syncGauge + amount);

        // 서하 syncPassive 기준: cold 1.5× / resonance 1.25× / erosion 1.8×
        float GetSyncMult()
        {
            if (_data == null || _data.gaugePerAttack <= 0f) return 1f;
            if (_syncGauge >= 67f) return 1.8f;
            if (_syncGauge >= 34f) return 1.25f;
            return 1.5f;
        }

        // ── 스킬 메서드 ──────────────────────────────────────────────────────

        public bool UseSkill0(SpriteEnemyController specificTarget = null)
        {
            if (_data == null || _data.skill0Name.Length == 0) return false;
            if (_skill0CdLeft > 0f || _isDead) return false;
            var target = specificTarget != null ? specificTarget : FindNearestEnemy();
            if (target == null) return false;
            FaceTarget(target.transform.position);
            if (anim) anim.SetTrigger(Skill0Trigger);
            target.Health.TakeDamage(attackDamage * _data.skill0Mult * GetSyncMult());
            _skill0CdLeft = _data.skill0Cooldown;
            GainGauge(15f);
            return true;
        }

        public bool UseSkill1(List<SpriteEnemyController> specificTargets = null)
        {
            if (_data == null || _data.skill1Name.Length == 0) return false;
            if (_skill1CdLeft > 0f || _isDead) return false;
            var targets = specificTargets ?? FindEnemiesInRange(searchRange * 2f);
            if (targets.Count == 0) return false;
            FaceTarget(targets[0].transform.position);
            if (anim) anim.SetTrigger(Skill1Trigger);
            float syncMult = GetSyncMult();
            foreach (var t in targets)
            {
                if (t == null || !t.IsAlive) continue;
                t.Health.TakeDamage(attackDamage * _data.skill1Mult * syncMult);
            }
            _skill1CdLeft = _data.skill1Cooldown;
            GainGauge(20f);
            return true;
        }

        public bool UseUltimate(SpriteEnemyController specificTarget = null)
        {
            if (_data == null || _data.skillUltName.Length == 0) return false;
            if (_syncGauge < 100f || _isDead) return false;
            var target = specificTarget != null ? specificTarget : (FindNearestEnemy() ?? FindAnyEnemy());
            if (target == null) return false;
            FaceTarget(target.transform.position);
            if (anim) anim.SetTrigger(UltTrigger);
            target.Health.TakeDamage(attackDamage * _data.skillUltMult * GetSyncMult());
            _syncGauge = 0f;
            return true;
        }

        List<SpriteEnemyController> FindEnemiesInRange(float range)
        {
            var list = new List<SpriteEnemyController>();
            foreach (var e in SpriteEnemyController.Active)
            {
                if (e == null || !e.IsAlive) continue;
                if (Vector3.Distance(transform.position, e.transform.position) <= range)
                    list.Add(e);
            }
            return list;
        }

        SpriteEnemyController FindAnyEnemy()
        {
            foreach (var e in SpriteEnemyController.Active)
                if (e != null && e.IsAlive) return e;
            return null;
        }

        // ── OnGUI: HP 바 + 심연감응 게이지 바 ───────────────────────────────

        void OnGUI()
        {
            if (_health == null || !_health.IsAlive || Camera.main == null) return;

            Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 1.1f);
            if (screenPos.z < 0f) return;

            float pct = _health.Current / _health.Max;
            const float barW = 60f, barH = 7f;
            float bx = screenPos.x - barW * 0.5f;
            float by = Screen.height - screenPos.y - barH * 0.5f;

            // HP 바
            GUI.color = new Color(0.08f, 0.08f, 0.08f, 0.85f);
            GUI.DrawTexture(new Rect(bx, by, barW, barH), Texture2D.whiteTexture);
            GUI.color = pct > 0.66f
                ? new Color(0.2f, 0.9f, 0.3f)
                : pct > 0.33f ? new Color(1f, 0.8f, 0.1f) : new Color(1f, 0.25f, 0.2f);
            GUI.DrawTexture(new Rect(bx, by, barW * pct, barH), Texture2D.whiteTexture);

            // 심연감응 게이지 바 (스킬 있는 유닛만)
            if (_data != null && _data.gaugePerAttack > 0f)
            {
                float gaugePct = _syncGauge / 100f;
                Color gaugeCol = _syncGauge >= 100f ? Color.yellow
                               : _syncGauge >= 67f  ? new Color(1f, 0.5f, 0.1f)
                               : _syncGauge >= 34f  ? new Color(0.3f, 0.9f, 1f)
                               :                      new Color(0.3f, 0.5f, 1f);
                float gy = by + barH + 2f;
                GUI.color = new Color(0.08f, 0.08f, 0.08f, 0.7f);
                GUI.DrawTexture(new Rect(bx, gy, barW, 5f), Texture2D.whiteTexture);
                GUI.color = gaugeCol;
                GUI.DrawTexture(new Rect(bx, gy, barW * gaugePct, 5f), Texture2D.whiteTexture);
            }

            GUI.color = Color.white;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(0f, 1f, 0.4f, 0.08f);
            Gizmos.DrawSphere(transform.position, searchRange);
            Gizmos.color = new Color(0f, 1f, 0.4f, 0.5f);
            Gizmos.DrawWireSphere(transform.position, searchRange);
        }
    }
}
