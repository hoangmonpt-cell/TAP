using System;
using UnityEngine;
using UnityEngine.AI;
using VStrike.Combat;
using VStrike.Round;
using VStrike.Weapons;

namespace VStrike.AI
{
    public enum BotRole
    {
        Duelist,
        Sentinel,
        Controller
    }

    /// <summary>
    /// Controls bot locomotion via NavMeshAgent and weapon trigger.
    /// Halts movement when firing and humanizes reaction delays.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class AIAgentController : MonoBehaviour
    {
        [Header("Bot Configuration")]
        [SerializeField] private BotRole _role = BotRole.Duelist;
        [SerializeField] private Team _team = Team.Defenders;
        [SerializeField] private float _minReactionDelay = 0.30f;
        [SerializeField] private float _maxReactionDelay = 0.45f;
        [SerializeField] private float _burstInterval = 0.15f;
        [SerializeField] private int _shotsPerBurst = 3;

        [Header("References")]
        [SerializeField] private WeaponController _weaponController;
        [SerializeField] private Damageable _damageable;
        private NavMeshAgent _navAgent;

        private Transform _currentTarget;
        private float _timeTargetSpotted = -1f;
        private float _currentReactionTime = 0.35f;
        private float _burstTimer = 0f;
        private int _shotsFiredInCurrentBurst = 0;
        private bool _isAimingAtTarget = false;

        public BotRole Role => _role;
        public Team Team => _team;
        public NavMeshAgent NavAgent => _navAgent;
        public Transform CurrentTarget => _currentTarget;
        public bool IsAimingAtTarget => _isAimingAtTarget;

        private void Awake()
        {
            _navAgent = GetComponent<NavMeshAgent>();
            if (_damageable == null) _damageable = GetComponent<Damageable>();
            if (_weaponController == null) _weaponController = GetComponentInChildren<WeaponController>();
        }

        public void SetTeam(Team team)
        {
            _team = team;
        }

        public void MoveToDestination(Vector3 destination)
        {
            if (_navAgent != null && _navAgent.isOnNavMesh)
            {
                _navAgent.isStopped = false;
                _navAgent.SetDestination(destination);
            }
        }

        public void StopMoving()
        {
            if (_navAgent != null && _navAgent.isOnNavMesh)
            {
                _navAgent.isStopped = true;
                _navAgent.velocity = Vector3.zero;
            }
        }

        public void AcquireTarget(Transform target)
        {
            if (_currentTarget == target) return;

            _currentTarget = target;
            _timeTargetSpotted = Time.time;
            _currentReactionTime = UnityEngine.Random.Range(_minReactionDelay, _maxReactionDelay);
            _shotsFiredInCurrentBurst = 0;
            _isAimingAtTarget = false;
        }

        public void LoseTarget()
        {
            _currentTarget = null;
            _timeTargetSpotted = -1f;
            _isAimingAtTarget = false;
            _shotsFiredInCurrentBurst = 0;
        }

        private void Update()
        {
            if (_damageable != null && !_damageable.IsAlive)
            {
                StopMoving();
                return;
            }

            if (_currentTarget != null)
            {
                HandleTargetEngagement();
            }
        }

        private void HandleTargetEngagement()
        {
            Vector3 targetPos = _currentTarget.position;
            Vector3 aimDir = (targetPos - transform.position);
            aimDir.y = 0;

            if (aimDir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(aimDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 10f);
            }

            // Stop moving to stabilize tactical gunplay spread
            StopMoving();

            // Reaction delay check
            if (Time.time - _timeTargetSpotted < _currentReactionTime)
            {
                return;
            }

            _isAimingAtTarget = true;

            // Burst fire loop
            _burstTimer -= Time.deltaTime;
            if (_burstTimer <= 0f)
            {
                if (_weaponController != null)
                {
                    _weaponController.TryFire();
                }

                _shotsFiredInCurrentBurst++;
                if (_shotsFiredInCurrentBurst >= _shotsPerBurst)
                {
                    _shotsFiredInCurrentBurst = 0;
                    _burstTimer = 0.5f; // Wait between bursts for recoil reset
                }
                else
                {
                    _burstTimer = _burstInterval;
                }
            }
        }
    }
}
