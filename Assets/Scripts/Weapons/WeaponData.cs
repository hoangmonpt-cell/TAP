using UnityEngine;
using VStrike.Player;

namespace VStrike.Weapons
{
    [CreateAssetMenu(fileName = "NewWeaponData", menuName = "VStrike/Weapon Data")]
    public class WeaponData : ScriptableObject
    {
        [Header("General Info")]
        [SerializeField] private string _weaponName = "Vandal Rifle";
        [SerializeField] private float _fireRate = 0.105f; // Seconds between shots
        [SerializeField] private float _maxRange = 100f;

        [Header("Damage Profile")]
        [SerializeField] private float _damageHead = 150f;
        [SerializeField] private float _damageBody = 36f;
        [SerializeField] private float _damageLegs = 28f;

        [Header("Dynamic Spread (Radians)")]
        [SerializeField] private float _spreadIdle = 0.003f;
        [SerializeField] private float _spreadWalk = 0.006f;
        [SerializeField] private float _spreadRun = 0.065f;
        [SerializeField] private float _spreadAirborne = 0.120f;

        [Header("Recoil Profile")]
        [SerializeField] private float _recoilPitchKick = 0.75f;
        [SerializeField] private float _recoilYawKickRange = 0.25f;

        [Header("Ammo & Reload")]
        [SerializeField] private int _magazineCapacity = 25;
        [SerializeField] private int _maxReserveAmmo = 75;
        [SerializeField] private float _reloadDuration = 2.2f;

        public string WeaponName => _weaponName;
        public float FireRate => _fireRate;
        public float MaxRange => _maxRange;
        public float DamageHead => _damageHead;
        public float DamageBody => _damageBody;
        public float DamageLegs => _damageLegs;
        public float RecoilPitchKick => _recoilPitchKick;
        public float RecoilYawKickRange => _recoilYawKickRange;
        public int MagazineCapacity => _magazineCapacity;
        public int MaxReserveAmmo => _maxReserveAmmo;
        public float ReloadDuration => _reloadDuration;

        public void Initialize(string weaponName, float fireRate, float headDmg, float bodyDmg, float legDmg, int magCapacity, int maxReserve, float reloadDuration = 2.2f)
        {
            _weaponName = weaponName;
            _fireRate = fireRate;
            _damageHead = headDmg;
            _damageBody = bodyDmg;
            _damageLegs = legDmg;
            _magazineCapacity = magCapacity;
            _maxReserveAmmo = maxReserve;
            _reloadDuration = reloadDuration;
        }

        /// <summary>
        /// Returns the spread cone angle in radians based on the current player velocity state.
        /// </summary>
        public float GetSpreadAngle(VelocityState state)
        {
            return state switch
            {
                VelocityState.Idle => _spreadIdle,
                VelocityState.Walking => _spreadWalk,
                VelocityState.Running => _spreadRun,
                VelocityState.Airborne => _spreadAirborne,
                _ => _spreadRun
            };
        }
    }
}
