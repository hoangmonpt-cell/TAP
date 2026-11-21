using System;
using UnityEngine;

namespace VStrike.Combat
{
    public enum ArmorType
    {
        None,
        LightShield,
        HeavyShield
    }

    /// <summary>
    /// Manages entity health, dynamic armor capacity (Light 25 HP / Heavy 50 HP), absorption, and death lifecycle events.
    /// Armor absorbs 66% of incoming damage until depleted.
    /// </summary>
    public class Damageable : MonoBehaviour
    {
        public const float LIGHT_SHIELD_HP = 25f;
        public const float HEAVY_SHIELD_HP = 50f;
        public const int LIGHT_SHIELD_COST = 400;
        public const int HEAVY_SHIELD_COST = 1000;

        [Header("Vital Stats")]
        [SerializeField] private float _maxHealth = 100f;
        [SerializeField] private float _maxArmor = 50f;

        private float _currentHealth;
        private float _currentArmor;
        private ArmorType _currentArmorType = ArmorType.None;
        private bool _isDead = false;

        public float CurrentHealth => _currentHealth;
        public float MaxHealth => _maxHealth;
        public float CurrentArmor => _currentArmor;
        public float MaxArmor => _maxArmor;
        public ArmorType CurrentArmorType => _currentArmorType;
        public bool IsDead => _isDead;
        public bool IsAlive => !_isDead;

        public event Action<float, bool, Vector3> OnDamageTaken;
        public event Action<Vector3> OnDied;
        public event Action<ArmorType, float> OnArmorEquipped;

        private void Awake()
        {
            ResetVitals();
        }

        public void ResetVitals()
        {
            _currentHealth = _maxHealth;
            _currentArmor = 0f;
            _maxArmor = 0f;
            _currentArmorType = ArmorType.None;
            _isDead = false;
        }

        /// <summary>
        /// Equips shield armor (Light = 25 HP, Heavy = 50 HP).
        /// </summary>
        public void EquipArmor(ArmorType type)
        {
            _currentArmorType = type;
            switch (type)
            {
                case ArmorType.LightShield:
                    _maxArmor = LIGHT_SHIELD_HP;
                    _currentArmor = LIGHT_SHIELD_HP;
                    break;
                case ArmorType.HeavyShield:
                    _maxArmor = HEAVY_SHIELD_HP;
                    _currentArmor = HEAVY_SHIELD_HP;
                    break;
                default:
                    _maxArmor = 0f;
                    _currentArmor = 0f;
                    break;
            }

            OnArmorEquipped?.Invoke(_currentArmorType, _currentArmor);
        }

        /// <summary>
        /// Applies damage with armor absorption (armor absorbs 66% of incoming damage).
        /// </summary>
        public void ApplyDamage(float damage, bool isHeadshot, Vector3 hitPoint, Vector3 hitNormal)
        {
            if (_isDead || damage <= 0f) return;

            float remainingDamage = damage;

            // Armor absorption logic (66% damage reduction diverted to armor)
            if (_currentArmor > 0f)
            {
                float armorAbsorbAmount = remainingDamage * 0.66f;
                float actualArmorDeduction = Mathf.Min(_currentArmor, armorAbsorbAmount);

                _currentArmor -= actualArmorDeduction;
                remainingDamage -= actualArmorDeduction;

                if (_currentArmor <= 0f)
                {
                    _currentArmorType = ArmorType.None;
                }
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
