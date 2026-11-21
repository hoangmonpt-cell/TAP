using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VStrike.Abilities;
using VStrike.Combat;
using VStrike.Round;
using VStrike.Weapons;

namespace VStrike.UI
{
    /// <summary>
    /// Master Tactical HUD Controller:
    /// Displays Health, Armor, Ammo, Ability Cooldowns, Interaction Progress bar (F),
    /// Round timer, and Killfeed.
    /// </summary>
    public class TacticalHUDController : MonoBehaviour
    {
        [Header("Vitals UI")]
        [SerializeField] private TextMeshProUGUI _healthText;
        [SerializeField] private Slider _healthSlider;
        [SerializeField] private TextMeshProUGUI _armorText;
        [SerializeField] private Slider _armorSlider;

        [Header("Weapon UI")]
        [SerializeField] private TextMeshProUGUI _ammoText;
        [SerializeField] private Slider _reloadSlider;

        [Header("Abilities UI")]
        [SerializeField] private TextMeshProUGUI _smokeChargesText;
        [SerializeField] private TextMeshProUGUI _dashCooldownText;
        [SerializeField] private Image _dashCooldownFill;

        [Header("Interaction / Spike UI")]
        [SerializeField] private GameObject _interactionPanel;
        [SerializeField] private Slider _interactionProgressSlider;
        [SerializeField] private TextMeshProUGUI _interactionPromptText;
        [SerializeField] private TextMeshProUGUI _roundTimerText;
        [SerializeField] private TextMeshProUGUI _phaseText;

        [Header("Sub-controllers")]
        [SerializeField] private CrosshairDynamic _crosshair;
        [SerializeField] private HitMarkerUI _hitMarker;

        // References to hook
        private Damageable _playerDamageable;
        private WeaponController _playerWeapon;
        private AbilityManager _playerAbilities;
        private RoundManager _roundManager;
        private SpikeController _spikeController;

        public CrosshairDynamic Crosshair => _crosshair;
        public HitMarkerUI HitMarker => _hitMarker;

        public void BindPlayer(
            Damageable damageable,
            WeaponController weapon,
            AbilityManager abilities,
            RoundManager roundManager,
            SpikeController spike)
        {
            _playerDamageable = damageable;
            _playerWeapon = weapon;
            _playerAbilities = abilities;
            _roundManager = roundManager;
            _spikeController = spike;

            if (_crosshair != null && _playerWeapon != null)
            {
                _crosshair.BindWeapon(_playerWeapon);
            }

            if (_playerWeapon != null)
            {
                _playerWeapon.OnHitEnemy += HandleHitEnemy;
            }

            if (_playerAbilities != null)
            {
                _playerAbilities.OnSmokeChargesChanged += UpdateSmokeDisplay;
                _playerAbilities.OnDashCooldownUpdated += UpdateDashDisplay;
            }
        }

        private void OnDestroy()
        {
            if (_playerWeapon != null)
            {
                _playerWeapon.OnHitEnemy -= HandleHitEnemy;
            }

            if (_playerAbilities != null)
            {
                _playerAbilities.OnSmokeChargesChanged -= UpdateSmokeDisplay;
                _playerAbilities.OnDashCooldownUpdated -= UpdateDashDisplay;
            }
        }

        private void Update()
        {
            UpdateVitals();
            UpdateWeaponAmmo();
            UpdateRoundTimer();
        }

        private void UpdateVitals()
        {
            if (_playerDamageable == null) return;

            if (_healthText != null) _healthText.text = Mathf.CeilToInt(_playerDamageable.CurrentHealth).ToString();
            if (_healthSlider != null) _healthSlider.value = _playerDamageable.CurrentHealth / _playerDamageable.MaxHealth;

            if (_armorText != null) _armorText.text = Mathf.CeilToInt(_playerDamageable.CurrentArmor).ToString();
            if (_armorSlider != null) _armorSlider.value = _playerDamageable.CurrentArmor / _playerDamageable.MaxArmor;
        }

        private void UpdateWeaponAmmo()
        {
            if (_playerWeapon == null) return;

            if (_ammoText != null)
            {
                _ammoText.text = $"{_playerWeapon.CurrentAmmo} / {_playerWeapon.ReserveAmmo}";
            }

            if (_reloadSlider != null)
            {
                _reloadSlider.gameObject.SetActive(_playerWeapon.IsReloading);
                if (_playerWeapon.IsReloading)
                {
                    _reloadSlider.value = _playerWeapon.ReloadProgress;
                }
            }
        }

        private void UpdateSmokeDisplay(int charges)
        {
            if (_smokeChargesText != null)
            {
                _smokeChargesText.text = $"[E] Smoke: {charges}";
            }
        }

        private void UpdateDashDisplay(float currentCd, float maxCd)
        {
            if (_dashCooldownFill != null)
            {
                _dashCooldownFill.fillAmount = maxCd > 0 ? (1f - (currentCd / maxCd)) : 1f;
            }

            if (_dashCooldownText != null)
            {
                _dashCooldownText.text = currentCd > 0.05f ? $"{currentCd:0.0}s" : "[Q] Ready";
            }
        }

        private void UpdateRoundTimer()
        {
            if (_roundManager == null) return;

            if (_roundTimerText != null)
            {
                int minutes = Mathf.FloorToInt(_roundManager.RoundTimer / 60f);
                int seconds = Mathf.FloorToInt(_roundManager.RoundTimer % 60f);
                _roundTimerText.text = $"{minutes:00}:{seconds:00}";
            }

            if (_phaseText != null)
            {
                _phaseText.text = _roundManager.CurrentPhase.ToString();
            }
        }

        public void SetInteractionProgress(bool visible, float progress, string prompt = "")
        {
            if (_interactionPanel != null)
            {
                _interactionPanel.SetActive(visible);
            }

            if (_interactionProgressSlider != null)
            {
                _interactionProgressSlider.value = progress;
            }

            if (_interactionPromptText != null)
            {
                _interactionPromptText.text = prompt;
            }
        }

        private void HandleHitEnemy(HitboxType hitbox, float damage)
        {
            if (_hitMarker != null)
            {
                bool isHeadshot = hitbox == HitboxType.Head;
                _hitMarker.TriggerHitMarker(isHeadshot);
            }
        }
    }
}
