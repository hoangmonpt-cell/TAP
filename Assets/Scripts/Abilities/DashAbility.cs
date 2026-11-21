using System;
using UnityEngine;
using VStrike.Player;

namespace VStrike.Abilities
{
    /// <summary>
    /// Executes a rapid burst dash in the player's movement direction.
    /// </summary>
    public class DashAbility : MonoBehaviour
    {
        [Header("Dash Configuration")]
        [SerializeField] private float _dashSpeed = 24.0f;
        [SerializeField] private float _dashDuration = 0.22f;
        [SerializeField] private float _dashCooldown = 8.0f;
        [SerializeField] private int _killsToRecharge = 2;

        [Header("References")]
        [SerializeField] private PlayerMovement _movement;

        private float _cooldownTimer = 0f;
        private float _activeDashTimer = 0f;
        private Vector3 _dashDirection = Vector3.forward;
        private int _killCounter = 0;

        public float DashCooldown => _dashCooldown;
        public float CooldownDuration => _dashCooldown;
        public float CooldownRemaining => Mathf.Max(0f, _cooldownTimer);
        public bool IsOnCooldown => _cooldownTimer > 0f;
        public bool IsDashing => _activeDashTimer > 0f;
        public bool CanDash => _cooldownTimer <= 0f && _activeDashTimer <= 0f;

        public event Action OnDashExecuted;
        public event Action OnDashEnded;

        private void Awake()
        {
            if (_movement == null) _movement = GetComponentInParent<PlayerMovement>();
        }

        private void Update()
        {
            // Cooldown countdown
            if (_cooldownTimer > 0f)
            {
                _cooldownTimer -= Time.deltaTime;
            }

            // Active dash execution
            if (_activeDashTimer > 0f)
            {
                _activeDashTimer -= Time.deltaTime;
                if (_movement != null)
                {
                    _movement.ApplyImpulse(_dashDirection * _dashSpeed);
                }

                if (_activeDashTimer <= 0f)
                {
                    OnDashEnded?.Invoke();
                }
            }
        }

        /// <summary>
        /// Attempts to trigger a forward dash.
        /// </summary>
        public bool TryDash()
        {
            return TryDash(Vector2.up);
        }

        /// <summary>
        /// Attempts to trigger a dash in the specified horizontal input direction.
        /// </summary>
        public bool TryDash(Vector2 inputDirection)
        {
            if (!CanDash) return false;

            Transform playerTransform = _movement != null ? _movement.transform : transform;

            Vector3 worldDir = playerTransform.right * inputDirection.x + playerTransform.forward * inputDirection.y;
            if (worldDir.sqrMagnitude < 0.01f)
            {
                worldDir = playerTransform.forward;
            }
            else
            {
                worldDir.Normalize();
            }

            _dashDirection = worldDir;
            _activeDashTimer = _dashDuration;
            _cooldownTimer = _dashCooldown;

            OnDashExecuted?.Invoke();
            return true;
        }

        /// <summary>
        /// Registers a confirmed enemy kill. 2 kills fully recharges the dash cooldown.
        /// </summary>
        public void RegisterKill()
        {
            _killCounter++;
            if (_killCounter >= _killsToRecharge)
            {
                _killCounter = 0;
                _cooldownTimer = 0f;
            }
        }
    }
}
