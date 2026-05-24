using UnityEngine;

namespace Prototype.SpriteCombat
{
    [CreateAssetMenu(fileName = "NewAgentData", menuName = "BWN/Prototype/AgentData")]
    public class AgentData : ScriptableObject
    {
        public string     id                      = "Agent";
        public string     displayName             = "Agent";
        public SlotType   slotType                = SlotType.Melee;
        public Color      cardColor               = new Color(0.5f, 0.5f, 0.8f, 1f);
        public float      maxHp                   = 100f;
        public float      searchRange             = 4f;
        public float      attackDamage            = 25f;
        public float      attackCooldown          = 1.2f;
        public float      attackHitDelay          = 0.35f;
        public bool       spriteDefaultFacingRight = false;
        public GameObject prefab;

        [Header("Skills")]
        public string skill0Name     = "";
        public float  skill0Mult     = 2.0f;
        public float  skill0Cooldown = 8f;
        public string skill1Name     = "";
        public float  skill1Mult     = 1.3f;
        public float  skill1Cooldown = 12f;
        public string skillUltName   = "";
        public float  skillUltMult   = 3.8f;
        public float  gaugePerAttack = 25f;

        [Header("Skill Effects")]
        public Sprite skill0EffectSprite;
        public Sprite skill1EffectSprite;
        public Sprite skillUltEffectSprite;
    }
}
