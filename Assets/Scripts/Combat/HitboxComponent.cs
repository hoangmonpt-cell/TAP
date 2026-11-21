using UnityEngine;

namespace VStrike.Combat
{
    public enum HitboxType
    {
        Head,
        Body,
        Legs
    }

    /// <summary>
    /// Attached to specific body colliders (Head, Torso, Legs) to provide localized damage routing.
    /// </summary>
    public class HitboxComponent : MonoBehaviour
    {
        [SerializeField] private HitboxType _hitboxType = HitboxType.Body;
        [SerializeField] private Damageable _targetDamageable;

        public HitboxType HitboxType => _hitboxType;
        public Damageable TargetDamageable => _targetDamageable;

        private void Awake()
        {
            if (_targetDamageable == null)
            {
                _targetDamageable = GetComponentInParent<Damageable>();
            }
        }

        public void Initialize(HitboxType type, Damageable damageable)
        {
            _hitboxType = type;
            _targetDamageable = damageable;
        }

        public void TakeHit(float baseHeadDmg, float baseBodyDmg, float baseLegsDmg, Vector3 hitPoint, Vector3 hitNormal)
        {
            if (_targetDamageable == null)
            {
                _targetDamageable = GetComponentInParent<Damageable>();
            }

            if (_targetDamageable == null) return;

            float damage = _hitboxType switch
            {
                HitboxType.Head => baseHeadDmg,
                HitboxType.Body => baseBodyDmg,
                HitboxType.Legs => baseLegsDmg,
                _ => baseBodyDmg
            };

            bool isHeadshot = (_hitboxType == HitboxType.Head);
            _targetDamageable.ApplyDamage(damage, isHeadshot, hitPoint, hitNormal);
        }
    }
}
