using UnityEngine;
using VStrike.Player;

namespace VStrike.Weapons
{
    public enum WeaponCategory
    {
        Sidearm,
        SMG,
        Shotgun,
        Rifle,
        Sniper,
        Heavy,
        Melee
    }

    [CreateAssetMenu(fileName = "NewWeaponData", menuName = "VStrike/Weapon Data")]
    public class WeaponData : ScriptableObject
    {
        [Header("General Info")]
        [SerializeField] private string _weaponName = "Vandal Rifle";
        [SerializeField] private WeaponCategory _category = WeaponCategory.Rifle;
        [SerializeField] private int _cost = 2900;
        [SerializeField] private GameObject _weaponPrefab; // Optional visual prefab (e.g. from PolyOne)

        [Header("Firing Specs")]
        [SerializeField] private float _fireRate = 0.105f; // Seconds between shots
        [SerializeField] private float _maxRange = 100f;
        [SerializeField] private bool _isAutomatic = true;
        [SerializeField] private bool _isSilenced = false;

        [Header("Damage Profile")]
        [SerializeField] private float _damageHead = 160f;
        [SerializeField] private float _damageBody = 40f;
        [SerializeField] private float _damageLegs = 34f;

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

        [Header("Viewmodel Alignment")]
        [SerializeField] private Vector3 _viewmodelOffset = Vector3.zero;
        [SerializeField] private Vector3 _viewmodelEuler = Vector3.zero;
        [SerializeField] private float _viewmodelScale = 1.0f;

        public string WeaponName => _weaponName;
        public WeaponCategory Category => _category;
        public int Cost => _cost;
        public GameObject WeaponPrefab => _weaponPrefab;
        public Vector3 ViewmodelOffset => _viewmodelOffset;
        public Vector3 ViewmodelEuler => _viewmodelEuler;
        public float ViewmodelScale => _viewmodelScale;
        public float FireRate => _fireRate;
        public float MaxRange => _maxRange;
        public bool IsAutomatic => _isAutomatic;
        public bool IsSilenced => _isSilenced;
        public float DamageHead => _damageHead;
        public float DamageBody => _damageBody;
        public float DamageLegs => _damageLegs;
        public float RecoilPitchKick => _recoilPitchKick;
        public float RecoilYawKickRange => _recoilYawKickRange;
        public int MagazineCapacity => _magazineCapacity;
        public int MaxReserveAmmo => _maxReserveAmmo;
        public float ReloadDuration => _reloadDuration;

        public void Initialize(
            string weaponName,
            WeaponCategory category,
            int cost,
            float fireRate,
            float headDmg,
            float bodyDmg,
            float legDmg,
            int magCapacity,
            int maxReserve,
            float reloadDuration = 2.2f,
            bool isAutomatic = true,
            bool isSilenced = false,
            GameObject prefab = null,
            Vector3 viewmodelOffset = default,
            Vector3 viewmodelEuler = default,
            float viewmodelScale = 1.0f)
        {
            _weaponName = weaponName;
            _category = category;
            _cost = cost;
            _fireRate = fireRate;
            _damageHead = headDmg;
            _damageBody = bodyDmg;
            _damageLegs = legDmg;
            _magazineCapacity = magCapacity;
            _maxReserveAmmo = maxReserve;
            _reloadDuration = reloadDuration;
            _isAutomatic = isAutomatic;
            _isSilenced = isSilenced;
            _weaponPrefab = prefab;
            _viewmodelOffset = viewmodelOffset;
            _viewmodelEuler = viewmodelEuler;
            _viewmodelScale = viewmodelScale > 0.0001f ? viewmodelScale : 1.0f;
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
