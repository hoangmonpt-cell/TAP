using UnityEngine;
using VStrike.Round;

namespace VStrike.AI
{
    public enum BotState
    {
        Idle,
        Patrolling,
        AttackingSite,
        DefendingSite,
        EngagingTarget,
        PlantingSpike,
        DefusingSpike
    }

    /// <summary>
    /// Brain of the AI bot:
    /// Coordinates between perception, movement, site objectives, and Spike plant/defuse.
    /// </summary>
    [RequireComponent(typeof(AIAgentController))]
    [RequireComponent(typeof(AIPerception))]
    public class AIBotBrain : MonoBehaviour
    {
        [Header("State")]
        [SerializeField] private BotState _state = BotState.Idle;
        [SerializeField] private Transform[] _patrolWaypoints;
        [SerializeField] private Transform _siteATransform;
        [SerializeField] private Transform _siteBTransform;

        private AIAgentController _agentController;
        private AIPerception _perception;
        private SpikeController _activeSpike;
        private RoundManager _roundManager;
        private int _currentWaypointIndex = 0;

        public BotState State => _state;

        private void Awake()
        {
            _agentController = GetComponent<AIAgentController>();
            _perception = GetComponent<AIPerception>();
        }

        private void Start()
        {
            _activeSpike = Object.FindFirstObjectByType<SpikeController>();
            _roundManager = Object.FindFirstObjectByType<RoundManager>();

            if (_agentController.Team == Team.Attackers)
            {
                _state = BotState.AttackingSite;
            }
            else
            {
                _state = BotState.Patrolling;
            }
        }

        private void Update()
        {
            LookForEnemies();
            EvaluateObjectives();
            ExecuteCurrentState();
        }

        private void LookForEnemies()
        {
            // Scan for all combat entities
            AIAgentController[] otherBots = Object.FindObjectsByType<AIAgentController>(FindObjectsSortMode.None);
            Transform spottedEnemy = null;

            for (int i = 0; i < otherBots.Length; i++)
            {
                AIAgentController candidate = otherBots[i];
                if (candidate == _agentController) continue;
                if (candidate.Team == _agentController.Team) continue;

                if (_perception.CanSeeTarget(candidate.transform.position))
                {
                    spottedEnemy = candidate.transform;
                    break;
                }
            }

            if (spottedEnemy != null)
            {
                _agentController.AcquireTarget(spottedEnemy);
                _state = BotState.EngagingTarget;
            }
            else if (_state == BotState.EngagingTarget)
            {
                _agentController.LoseTarget();
                _state = BotState.Patrolling;
            }
        }

        private void EvaluateObjectives()
        {
            if (_state == BotState.EngagingTarget) return;

            // Spike is planted objective awareness
            if (_activeSpike != null && _activeSpike.State == SpikeState.Planted)
            {
                if (_agentController.Team == Team.Defenders)
                {
                    // Move to spike and defuse
                    float distToSpike = Vector3.Distance(transform.position, _activeSpike.transform.position);
                    if (distToSpike <= SpikeController.INTERACTION_RADIUS)
                    {
                        _state = BotState.DefusingSpike;
                    }
                    else
                    {
                        _state = BotState.DefendingSite;
                        _agentController.MoveToDestination(_activeSpike.transform.position);
                    }
                }
                else
                {
                    // Attackers defend planted spike from distance
                    _state = BotState.DefendingSite;
                }
            }
        }

        private void ExecuteCurrentState()
        {
            switch (_state)
            {
                case BotState.Patrolling:
                    ExecutePatrol();
                    break;
                case BotState.AttackingSite:
                    if (_siteATransform != null)
                    {
                        _agentController.MoveToDestination(_siteATransform.position);
                    }
                    break;
                case BotState.DefusingSpike:
                    if (_activeSpike != null)
                    {
                        _agentController.StopMoving();
                        _activeSpike.TryStartDefuse();
                        _activeSpike.ProgressDefuse(Time.deltaTime);
                    }
                    break;
            }
        }

        private void ExecutePatrol()
        {
            if (_patrolWaypoints == null || _patrolWaypoints.Length == 0) return;

            Transform targetWaypoint = _patrolWaypoints[_currentWaypointIndex];
            if (targetWaypoint == null) return;

            float dist = Vector3.Distance(transform.position, targetWaypoint.position);
            if (dist < 1.5f)
            {
                _currentWaypointIndex = (_currentWaypointIndex + 1) % _patrolWaypoints.Length;
            }
            else
            {
                _agentController.MoveToDestination(targetWaypoint.position);
            }
        }
    }
}
