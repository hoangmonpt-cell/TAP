using System;
using UnityEngine;
using VStrike.Round;

namespace VStrike.Economy
{
    /// <summary>
    /// Manages player credits, round rewards (Win/Loss/Loss streak), kill bonuses, and spike bonuses.
    /// Follows tactical shooter economic design:
    /// - Initial starting credits: 800
    /// - Max credit bank: 9,000
    /// - Round Win: +3,000
    /// - Round Loss: +1,900 base (+500 per consecutive loss up to max 2,900)
    /// - Kill Reward: +200
    /// - Spike Plant (Team): +300
    /// </summary>
    public class EconomyManager : MonoBehaviour
    {
        public const int STARTING_CREDITS = 800;
        public const int MAX_CREDITS = 9000;
        public const int WIN_REWARD = 3000;
        public const int LOSS_BASE_REWARD = 1900;
        public const int LOSS_STREAK_BONUS = 500;
        public const int MAX_LOSS_REWARD = 2900;
        public const int KILL_REWARD = 200;
        public const int SPIKE_PLANT_REWARD = 300;

        [Header("State")]
        [SerializeField] private int _currentCredits = STARTING_CREDITS;
        [SerializeField] private int _consecutiveLosses = 0;
        [SerializeField] private Team _playerTeam = Team.Attackers;

        [Header("References")]
        [SerializeField] private RoundManager _roundManager;

        public int CurrentCredits => _currentCredits;
        public int ConsecutiveLosses => _consecutiveLosses;
        public Team PlayerTeam => _playerTeam;

        public event Action<int> OnCreditsChanged;
        public event Action<int, string> OnCreditsTransaction; // amount, reason

        private void Awake()
        {
            if (_roundManager == null)
            {
                _roundManager = FindAnyObjectByType<RoundManager>();
            }

            if (_roundManager != null)
            {
                _roundManager.OnRoundEnded += HandleRoundEnded;
            }
        }

        private void OnDestroy()
        {
            if (_roundManager != null)
            {
                _roundManager.OnRoundEnded -= HandleRoundEnded;
            }
        }

        public void Initialize(int startingCredits = STARTING_CREDITS, Team team = Team.Attackers)
        {
            _currentCredits = Mathf.Clamp(startingCredits, 0, MAX_CREDITS);
            _playerTeam = team;
            _consecutiveLosses = 0;
            OnCreditsChanged?.Invoke(_currentCredits);
        }

        /// <summary>
        /// Attempts to purchase an item. Deducts credits if affordable.
        /// </summary>
        public bool TryPurchase(int cost)
        {
            if (cost < 0) return false;

            if (_currentCredits >= cost)
            {
                _currentCredits -= cost;
                OnCreditsChanged?.Invoke(_currentCredits);
                OnCreditsTransaction?.Invoke(-cost, "Purchase");
                return true;
            }

            return false;
        }

        /// <summary>
        /// Refunds or adds credits up to the maximum bank cap.
        /// </summary>
        public void AddCredits(int amount, string reason = "Reward")
        {
            if (amount <= 0) return;

            int oldCredits = _currentCredits;
            _currentCredits = Mathf.Min(MAX_CREDITS, _currentCredits + amount);
            int actualGain = _currentCredits - oldCredits;

            OnCreditsChanged?.Invoke(_currentCredits);
            OnCreditsTransaction?.Invoke(actualGain, reason);
        }

        /// <summary>
        /// Registers a kill bounty.
        /// </summary>
        public void RegisterKill()
        {
            AddCredits(KILL_REWARD, "Kill Bounty");
        }

        /// <summary>
        /// Registers team reward for planting spike.
        /// </summary>
        public void RegisterSpikePlant()
        {
            AddCredits(SPIKE_PLANT_REWARD, "Spike Plant Bonus");
        }

        /// <summary>
        /// Calculates payout for round outcome and awards credits.
        /// </summary>
        public void HandleRoundEnded(Team winningTeam, string winReason)
        {
            if (winningTeam == Team.None) return;

            bool isWin = (winningTeam == _playerTeam);

            if (isWin)
            {
                _consecutiveLosses = 0;
                AddCredits(WIN_REWARD, "Round Win");
            }
            else
            {
                int lossReward = CalculateLossPayout(_consecutiveLosses);
                _consecutiveLosses++;
                AddCredits(lossReward, $"Round Loss (Streak {_consecutiveLosses})");
            }
        }

        /// <summary>
        /// Calculates loss payout based on consecutive loss streak.
        /// </summary>
        public static int CalculateLossPayout(int currentLossStreak)
        {
            int reward = LOSS_BASE_REWARD + (currentLossStreak * LOSS_STREAK_BONUS);
            return Mathf.Min(MAX_LOSS_REWARD, reward);
        }

        /// <summary>
        /// Returns the minimum guaranteed credits the player will have next round.
        /// Useful for Buy Menu tactical planning HUD.
        /// </summary>
        public int CalculateMinNextRoundCredits()
        {
            int lossReward = CalculateLossPayout(_consecutiveLosses);
            return Mathf.Min(MAX_CREDITS, _currentCredits + lossReward);
        }
    }
}
