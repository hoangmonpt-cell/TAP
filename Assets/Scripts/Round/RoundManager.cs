using System;
using UnityEngine;

namespace VStrike.Round
{
    public enum Team
    {
        Attackers,
        Defenders,
        None
    }

    public enum RoundPhase
    {
        BuyPhase,
        ActionPhase,
        SpikePlanted,
        RoundEnd
    }

    /// <summary>
    /// Manages round lifecycle, win/loss rules, and player/bot team counts:
    /// - Attackers win if all Defenders eliminated or Spike detonates.
    /// - Defenders win if all Attackers eliminated (before plant) or Spike is defused.
    /// </summary>
    public class RoundManager : MonoBehaviour
    {
        [Header("Round Configuration")]
        [SerializeField] private float _buyPhaseDuration = 15f;
        [SerializeField] private float _roundTimeLimit = 100f; // 1:40 min
        [SerializeField] private SpikeController _spike;

        [Header("Team Tracking")]
        [SerializeField] private int _attackersAlive = 5;
        [SerializeField] private int _defendersAlive = 5;

        private RoundPhase _currentPhase = RoundPhase.BuyPhase;
        private float _roundTimer = 0f;
        private Team _winningTeam = Team.None;
        private string _winReason = "";

        public RoundPhase CurrentPhase => _currentPhase;
        public float RoundTimer => _roundTimer;
        public Team WinningTeam => _winningTeam;
        public string WinReason => _winReason;
        public int AttackersAlive => _attackersAlive;
        public int DefendersAlive => _defendersAlive;

        public event Action<RoundPhase> OnPhaseChanged;
        public event Action<Team, string> OnRoundEnded;

        private void Start()
        {
            if (_spike == null)
            {
                _spike = FindFirstObjectByType<SpikeController>();
            }

            HookSpikeEvents();
            StartBuyPhase();
        }

        private void HookSpikeEvents()
        {
            if (_spike == null) return;

            _spike.OnPlanted += HandleSpikePlanted;
            _spike.OnDefused += HandleSpikeDefused;
            _spike.OnDetonated += HandleSpikeDetonated;
        }

        private void OnDestroy()
        {
            if (_spike == null) return;

            _spike.OnPlanted -= HandleSpikePlanted;
            _spike.OnDefused -= HandleSpikeDefused;
            _spike.OnDetonated -= HandleSpikeDetonated;
        }

        public void StartBuyPhase()
        {
            _currentPhase = RoundPhase.BuyPhase;
            _roundTimer = _buyPhaseDuration;
            _winningTeam = Team.None;
            _winReason = "";
            OnPhaseChanged?.Invoke(_currentPhase);
        }

        public void StartActionPhase()
        {
            _currentPhase = RoundPhase.ActionPhase;
            _roundTimer = _roundTimeLimit;
            OnPhaseChanged?.Invoke(_currentPhase);
        }

        private void Update()
        {
            if (_currentPhase == RoundPhase.BuyPhase)
            {
                _roundTimer -= Time.deltaTime;
                if (_roundTimer <= 0f)
                {
                    StartActionPhase();
                }
            }
            else if (_currentPhase == RoundPhase.ActionPhase)
            {
                _roundTimer -= Time.deltaTime;
                if (_roundTimer <= 0f)
                {
                    // Time out without plant -> Defenders Win
                    EndRound(Team.Defenders, "Time Expired");
                }
            }
        }

        public void RegisterElimination(Team eliminatedPlayerTeam)
        {
            if (_currentPhase == RoundPhase.RoundEnd) return;

            if (eliminatedPlayerTeam == Team.Attackers)
            {
                _attackersAlive = Mathf.Max(0, _attackersAlive - 1);
                if (_attackersAlive == 0 && _currentPhase != RoundPhase.SpikePlanted)
                {
                    // Defenders win if all attackers eliminated before plant
                    EndRound(Team.Defenders, "Attackers Eliminated");
                }
            }
            else if (eliminatedPlayerTeam == Team.Defenders)
            {
                _defendersAlive = Mathf.Max(0, _defendersAlive - 1);
                if (_defendersAlive == 0)
                {
                    // Attackers win if all defenders eliminated
                    EndRound(Team.Attackers, "Defenders Eliminated");
                }
            }
        }

        private void HandleSpikePlanted(SiteId site)
        {
            _currentPhase = RoundPhase.SpikePlanted;
            OnPhaseChanged?.Invoke(_currentPhase);
        }

        private void HandleSpikeDefused()
        {
            EndRound(Team.Defenders, "Spike Defused");
        }

        private void HandleSpikeDetonated()
        {
            EndRound(Team.Attackers, "Spike Detonated");
        }

        public void EndRound(Team winner, string reason)
        {
            if (_currentPhase == RoundPhase.RoundEnd) return;

            _currentPhase = RoundPhase.RoundEnd;
            _winningTeam = winner;
            _winReason = reason;
            OnPhaseChanged?.Invoke(_currentPhase);
            OnRoundEnded?.Invoke(winner, reason);
        }

        public void SetAliveCounts(int attackers, int defenders)
        {
            _attackersAlive = attackers;
            _defendersAlive = defenders;
        }
    }
}
