using System;
using UnityEngine;

namespace Prototype.SpriteCombat
{
    public class SpriteHealth : MonoBehaviour
    {
        [SerializeField] float maxHp = 100f;

        float currentHp;

        public bool  IsAlive  => currentHp > 0f;
        public float Current  => currentHp;
        public float Max      => maxHp;

        public event Action        OnDeath;
        public event Action<float> OnDamaged;

        void Awake() => currentHp = maxHp;

        public void Init(float hp)
        {
            maxHp     = hp;
            currentHp = hp;
        }

        public void TakeDamage(float amount)
        {
            if (!IsAlive) return;

            currentHp = Mathf.Max(0f, currentHp - amount);
            OnDamaged?.Invoke(amount);

            if (currentHp <= 0f)
                OnDeath?.Invoke();
        }
    }
}
