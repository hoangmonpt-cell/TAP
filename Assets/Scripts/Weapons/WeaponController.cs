using System;
using System.Collections;
using UnityEngine;
using VStrike.Combat;
using VStrike.Player;

namespace VStrike.Weapons
{
    /// <summary>
    /// Executes raycast gunplay, dynamic spread calculation from player velocity, recoil kick, and ammo management.
    /// </summary>
    public class WeaponController : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private WeaponData _weaponData;
        [SerializeField] private LayerMask _hitscanLayerMask = ~0;

        [Header("Component Links")]
        [SerializeField] private Camera _firingCamera;
        [SerializeField] private FPSCamera _fpsCamera;
        [SerializeField] private PlayerMovement _playerMovement;
        [SerializeField] private Transform _muzzleTransform;
        [SerializeField] private LineRenderer _tracerPrefab;

        private int _currentAmmoInMag;
        private int _currentReserveAmmo;
        private float _lastFireTime = -10f;
        private bool _isReloading = false;

        public WeaponData CurrentWeaponData => _weaponData;
        public int CurrentAmmoInMag => _currentAmmoInMag;
        public int CurrentReserveAmmo => _currentReserveAmmo;
        public bool IsReloading => _isReloading;

        public event Action OnFired;
        public event Action OnEmptyFired;
        public event Action OnReloadStarted;
        public event Action OnReloadFinished;
        public event Action<bool, Vector3> OnHitConfirmed; // isHeadshot, hitPoint

        private void Awake()
        {
            if (_firingCamera == null) _firingCamera = Camera.main;
            if (_fpsCamera == null) _fpsCamera = GetComponentInParent<FPSCamera>();
            if (_playerMovement == null) _playerMovement = GetComponentInParent<PlayerMovement>();

            InitializeAmmo();
        }

        public void InitializeAmmo()
        {
            if (_weaponData != null)
            {
                _currentAmmoInMag = _weaponData.MagazineCapacity;
                _currentReserveAmmo = _weaponData.MaxReserveAmmo;
            }
        }

        /// <summary>
        /// Attempts to fire a weapon round with tactical spread and hitscan raycasting.
        /// </summary>
        public bool TryFire()
        {
            if (_isReloading || _weaponData == null) return false;

            if (Time.time - _lastFireTime < _weaponData.FireRate) return false;

            if (_currentAmmoInMag <= 0)
            {
                OnEmptyFired?.Invoke();
                return false;
            }

            _currentAmmoInMag--;
            _lastFireTime = Time.time;

            ExecuteShot();
            OnFired?.Invoke();

            return true;
        }

        private void ExecuteShot()
        {
            // 1. Calculate dynamic spread based on player velocity state
            VelocityState state = _playerMovement != null ? _playerMovement.CurrentVelocityState : VelocityState.Idle;
            float spreadAngle = _weaponData.GetSpreadAngle(state);

            // Generate uniform random deviation within cone angle
            Vector2 randomCircle = UnityEngine.Random.insideUnitCircle * spreadAngle;
            Transform camTransform = _firingCamera.transform;

            Vector3 shootDirection = camTransform.forward +
                                     camTransform.right * randomCircle.x +
                                     camTransform.up * randomCircle.y;
            shootDirection.Normalize();

            Vector3 rayOrigin = camTransform.position;
            Vector3 endPoint = rayOrigin + shootDirection * _weaponData.MaxRange;

            // 2. Raycast hit detection
            if (Physics.Raycast(rayOrigin, shootDirection, out RaycastHit hit, _weaponData.MaxRange, _hitscanLayerMask, QueryTriggerInteraction.Ignore))
            {
                endPoint = hit.point;

                // Check for Hitbox Component
                HitboxComponent hitbox = hit.collider.GetComponent<HitboxComponent>();
                if (hitbox != null)
                {
                    hitbox.TakeHit(_weaponData.DamageHead, _weaponData.DamageBody, _weaponData.DamageLegs, hit.point, hit.normal);
                    bool isHeadshot = (hitbox.HitboxType == HitboxType.Head);
                    OnHitConfirmed?.Invoke(isHeadshot, hit.point);
                }
                else
                {
                    // Direct Damageable fallback
                    Damageable directDamageable = hit.collider.GetComponentInParent<Damageable>();
                    if (directDamageable != null)
                    {
                        directDamageable.ApplyDamage(_weaponData.DamageBody, false, hit.point, hit.normal);
                        OnHitConfirmed?.Invoke(false, hit.point);
                    }
                }
            }

            // 3. Apply Camera Recoil Kick
            if (_fpsCamera != null)
            {
                float yawKick = UnityEngine.Random.Range(-_weaponData.RecoilYawKickRange, _weaponData.RecoilYawKickRange);
                _fpsCamera.AddRecoil(_weaponData.RecoilPitchKick, yawKick);
            }

            // 4. Spawn visual tracer beam
            SpawnTracer(rayOrigin, endPoint);
        }

        private void SpawnTracer(Vector3 from, Vector3 to)
        {
            if (_tracerPrefab == null) return;

            LineRenderer tracer = Instantiate(_tracerPrefab, from, Quaternion.identity);
            tracer.SetPosition(0, _muzzleTransform != null ? _muzzleTransform.position : from);
            tracer.SetPosition(1, to);
            Destroy(tracer.gameObject, 0.08f);
        }

        /// <summary>
        /// Initiates the weapon reload cycle.
        /// </summary>
        public bool TryReload()
        {
            if (_isReloading || _weaponData == null) return false;
            if (_currentAmmoInMag >= _weaponData.MagazineCapacity || _currentReserveAmmo <= 0) return false;

            StartCoroutine(ReloadCoroutine());
            return true;
        }

        private IEnumerator ReloadCoroutine()
        {
            _isReloading = true;
            OnReloadStarted?.Invoke();

            yield return new WaitForSeconds(_weaponData.ReloadDuration);

            int ammoNeeded = _weaponData.MagazineCapacity - _currentAmmoInMag;
            int ammoToLoad = Mathf.Min(ammoNeeded, _currentReserveAmmo);

            _currentAmmoInMag += ammoToLoad;
            _currentReserveAmmo -= ammoToLoad;

            _isReloading = false;
            OnReloadFinished?.Invoke();
        }
    }
}
