using UnityEngine;

namespace Prototype.SpriteCombat
{
    [CreateAssetMenu(fileName = "NewEnemyData", menuName = "BWN/Prototype/EnemyData")]
    public class EnemyData : ScriptableObject
    {
        public string     id             = "Enemy";
        public float      maxHp          = 100f;
        public float      moveSpeed      = 1.2f;
        public float      blockRadius    = 1.8f;
        public float      attackDamage   = 10f;
        public float      attackCooldown = 1.5f;
        public GameObject prefab;
    }
}
