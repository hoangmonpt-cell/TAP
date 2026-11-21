using System;
using UnityEngine;
using VStrike.Player;

namespace VStrike.Abilities
{
    /// <summary>
    /// Coordinates agent abilities (Smoke on E, Dash on Q).
    /// Dispatches cooldowns, input bindings, and ability instantiation.
    /// </summary>
    public class AbilityManager : MonoBehaviour
    {
        [Header("Ability References")]
        [SerializeField] private DashAbility _dashAbility;
        [SerializeField] private GameObject _smokeSpherePrefab;
        [SerializeField] private Transform _castOrigin;

        [Header("Key Bindings")]
        [SerializeField] private KeyCode _smokeKey = KeyCode.E;
        [SerializeField] private KeyCode _dashKey = KeyCode.Q;

        [Header("Smoke Configuration")]
        [SerializeField] private int _smokeCharges = 1;
        [SerializeField] private float _smokeDeploymentRange = 25f;

        public event Action<int> OnSmokeChargesChanged;
        public event Action<float, float> OnDashCooldownUpdated; // current, max

        public int SmokeCharges => _smokeCharges;
        public DashAbility Dash => _dashAbility;

        private void Awake()
        {
            if (_dashAbility == null)
            {
                _dashAbility = GetComponent<DashAbility>();
            }
        }

        private void Update()
        {
            HandleInputs();

            if (_dashAbility != null)
            {
                OnDashCooldownUpdated?.Invoke(_dashAbility.CooldownRemaining, _dashAbility.CooldownDuration);
            }
        }

        private void HandleInputs()
        {
            if (Input.GetKeyDown(_dashKey))
            {
                TryCastDash();
            }

            if (Input.GetKeyDown(_smokeKey))
            {
                TryCastSmoke();
            }
        }

        public bool TryCastDash()
        {
            if (_dashAbility == null) return false;
            return _dashAbility.TryDash();
        }

        public bool TryCastSmoke()
        {
            if (_smokeCharges <= 0) return false;

            Vector3 spawnPosition;
            if (_castOrigin != null)
            {
                spawnPosition = _castOrigin.position + _castOrigin.forward * Mathf.Min(_smokeDeploymentRange, 10f);
            }
            else
            {
                spawnPosition = transform.position + transform.forward * 5f;
            }

            if (_smokeSpherePrefab != null)
            {
                Instantiate(_smokeSpherePrefab, spawnPosition, Quaternion.identity);
            }
            else
            {
                // Fallback: create runtime sphere if no prefab assigned
                GameObject runtimeSmoke = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                runtimeSmoke.name = "SmokeSphere_Runtime";
                runtimeSmoke.transform.position = spawnPosition;
                runtimeSmoke.AddComponent<SmokeSphere>();
            }

            _smokeCharges--;
            OnSmokeChargesChanged?.Invoke(_smokeCharges);
            return true;
        }

        public void AddSmokeCharge(int count = 1)
        {
            _smokeCharges += count;
            OnSmokeChargesChanged?.Invoke(_smokeCharges);
        }

        public void NotifyEnemyKilled()
        {
            if (_dashAbility != null)
            {
                _dashAbility.RegisterKill();
            }
        }
    }
}
