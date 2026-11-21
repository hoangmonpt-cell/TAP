using System;
using UnityEngine;

namespace VStrike.Combat
{
    /// <summary>
    /// Manages entity health, armor absorption, and death lifecycle events.
    /// </summary>
    public class Damageable : MonoBehaviour
    {
        [Header("Vital Stats")]
        [SerializeField] private float _maxHealth = 100f;
        [SerializeField] private float _maxArmor = 50f;

        private float _currentHealth;
        private float _currentArmor;
        private bool _isDead = false;

        public float CurrentHealth => _currentHealth;
        public float MaxHealth => _maxHealth;
        public float CurrentArmor => _currentArmor;
        public float MaxArmor => _maxArmor;
        public bool IsDead => _isDead;
        public bool IsAlive => !_isDead;

        public event Action<float, bool, Vector3> OnDamageTaken;
        public event Action<Vector3> OnDied;

        private void Awake()
        {
            ResetVitals();
        }

        public void ResetVitals()
        {
            _currentHealth = _maxHealth;
            _currentArmor = _maxArmor;
            _isDead = false;
        }

        /// <summary>
        /// Applies damage with armor absorption (armor absorbs 66% of incoming damage).
        /// </summary>
        public void ApplyDamage(float damage, bool isHeadshot, Vector3 hitPoint, Vector3 hitNormal)
        {
            if (_isDead || damage <= 0f) return;

            float remainingDamage = damage;

            // Armor absorption logic
            if (_currentArmor > 0f)
            {
                float armorAbsorbAmount = remainingDamage * 0.66f;
                float actualArmorDeduction = Mathf.Min(_currentArmor, armorAbsorbAmount);

                _currentArmor -= actualArmorDeduction;
                remainingDamage -= actualArmorDeduction;
            }

            _currentHealth = Mathf.Max(0f, _currentHealth - remainingDamage);
            OnDamageTaken?.Invoke(damage, isHeadshot, hitPoint);

            if (_currentHealth <= 0f && !_isDead)
            {
                _isDead = true;
                OnDied?.Invoke(hitNormal);
            }
        }
    }
}
