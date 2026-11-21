using System;
using UnityEngine;
using UnityEngine.UIElements;
using VStrike.Combat;
using VStrike.Weapons;
using VStrike.Abilities;
using VStrike.Round;

namespace VStrike.UI
{
    /// <summary>
    /// Master UI Toolkit Controller driven by official Valorant HUD architecture:
    /// - 01 Minimap
    /// - 02 Match Status (Scores, Round Timer, 2 vs 3 Alive count)
    /// - 03 Kill Feed
    /// - 04 Player Status (Avatar, HP, Shield, Credits ¤800, Status Badge SLOWED)
    /// - 05 Ability Bar ([C], [Q], [E], [X] Ultimate)
    /// - 06 Weapon & Combat HUD (Vandal / Knife, Ammo, Ult Gem Points)
    /// - 07 Crosshair & Damage Direction Indicator
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class ValorantHUDController : MonoBehaviour
    {
        private UIDocument _uiDocument;
        private VisualElement _root;

        // 01 Minimap
        private Label _locationLabel;

        // 02 Match Status
        private Label _roundTimerText;
        private Label _aliveCountText;
        private Label _scoreLeftText;
        private Label _scoreRightText;

        // 04 Player Status
        private Label _healthValueText;
        private VisualElement _healthBarFill;
        private Label _armorValueText;
        private VisualElement _armorBarFill;
        private Label _creditsValueText;
        private VisualElement _statusBadge;
        private UnityEngine.UIElements.Image _agentPortraitImage;

        // 06 Weapon HUD
        private Label _weaponTitleText;
        private Label _ammoCurrentText;
        private Label _ammoReserveText;

        // 07 Center Combat
        private VisualElement _damageArc;
        private VisualElement _crosshairRoot;

        // Game References
        private Damageable _playerDamageable;
        private WeaponController _playerWeapon;
        private AbilityManager _playerAbilities;
        private RoundManager _roundManager;
        private SpikeController _spikeController;

        private float _damageArcFadeTimer = 0f;

        private void Awake()
        {
            _uiDocument = GetComponent<UIDocument>();
        }

        public void SetHUDVisible(bool visible)
        {
            if (_root == null && _uiDocument != null) _root = _uiDocument.rootVisualElement;
            if (_root != null)
            {
                _root.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }

        private void Start()
        {
            if (_playerDamageable == null)
            {
                Damageable dmg = GetComponentInParent<Damageable>() ?? GetComponent<Damageable>() ?? FindAnyObjectByType<Damageable>();
                WeaponController wep = GetComponentInChildren<WeaponController>() ?? FindAnyObjectByType<WeaponController>();
                AbilityManager ab = GetComponentInParent<AbilityManager>() ?? GetComponent<AbilityManager>() ?? FindAnyObjectByType<AbilityManager>();
                RoundManager rm = FindAnyObjectByType<RoundManager>();
                SpikeController spk = FindAnyObjectByType<SpikeController>();

                BindPlayer(dmg, wep, ab, rm, spk);
            }
        }

        private void OnEnable()
        {
            BindVisualElements();
        }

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

            if (_playerDamageable != null)
            {
                _playerDamageable.OnDamageTaken += HandleDamageTaken;
            }

            BindVisualElements();
        }

        private void OnDisable()
        {
            if (_playerDamageable != null)
            {
                _playerDamageable.OnDamageTaken -= HandleDamageTaken;
            }
        }

        private void BindVisualElements()
        {
            if (_uiDocument == null) _uiDocument = GetComponent<UIDocument>();
            if (_uiDocument == null) return;

            _root = _uiDocument.rootVisualElement;
            if (_root == null) return;

            // 01
            _locationLabel = _root.Q<Label>("LocationLabel");

            // 02
            _roundTimerText = _root.Q<Label>("RoundTimerText");
            _aliveCountText = _root.Q<Label>("AliveCountText");
            _scoreLeftText = _root.Q<Label>("ScoreLeftText");
            _scoreRightText = _root.Q<Label>("ScoreRightText");

            // 04
            _healthValueText = _root.Q<Label>("HealthValueText");
            _healthBarFill = _root.Q<VisualElement>("HealthBarFill");
            _armorValueText = _root.Q<Label>("ArmorValueText");
            _armorBarFill = _root.Q<VisualElement>("ArmorBarFill");
            _creditsValueText = _root.Q<Label>("CreditsValueText");
            _statusBadge = _root.Q<VisualElement>("StatusBadge");
            _agentPortraitImage = _root.Q<UnityEngine.UIElements.Image>("AgentPortraitImage");

            // Set Agent avatar if texture is available
            Sprite avatarSprite = Resources.Load<Sprite>("avatar_agent");
            if (avatarSprite != null && _agentPortraitImage != null)
            {
                _agentPortraitImage.sprite = avatarSprite;
            }

            // 06
            _weaponTitleText = _root.Q<Label>("WeaponTitleText");
            _ammoCurrentText = _root.Q<Label>("AmmoCurrentText");
            _ammoReserveText = _root.Q<Label>("AmmoReserveText");

            // 07
            _damageArc = _root.Q<VisualElement>("DamageArc");
            _crosshairRoot = _root.Q<VisualElement>("CrosshairRoot");

            if (_damageArc != null)
            {
                _damageArc.style.display = DisplayStyle.None;
            }
        }

        private void Update()
        {
            UpdatePlayerVitals();
            UpdateWeaponStatus();
            UpdateMatchStatus();
            UpdateDamageArcTimer();
        }

        private void UpdatePlayerVitals()
        {
            if (_playerDamageable == null) return;

            float curHp = _playerDamageable.CurrentHealth;
            float maxHp = _playerDamageable.MaxHealth;
            float curArmor = _playerDamageable.CurrentArmor;
            float maxArmor = _playerDamageable.MaxArmor;

            if (_healthValueText != null)
            {
                _healthValueText.text = Mathf.CeilToInt(curHp).ToString();
            }

            if (_healthBarFill != null && maxHp > 0f)
            {
                _healthBarFill.style.width = new Length((curHp / maxHp) * 100f, LengthUnit.Percent);
            }

            if (_armorValueText != null)
            {
                _armorValueText.text = Mathf.CeilToInt(curArmor).ToString();
            }

            if (_armorBarFill != null && maxArmor > 0f)
            {
                _armorBarFill.style.width = new Length((curArmor / maxArmor) * 100f, LengthUnit.Percent);
            }
        }

        private void UpdateWeaponStatus()
        {
            if (_playerWeapon == null) return;

            if (_weaponTitleText != null && _playerWeapon.CurrentWeaponData != null)
            {
                _weaponTitleText.text = _playerWeapon.CurrentWeaponData.WeaponName.ToUpper();
            }

            if (_ammoCurrentText != null)
            {
                _ammoCurrentText.text = _playerWeapon.CurrentAmmo.ToString();
            }

            if (_ammoReserveText != null)
            {
                _ammoReserveText.text = _playerWeapon.ReserveAmmo.ToString();
            }

            // Dynamic Crosshair Spread Scaling
            if (_crosshairRoot != null)
            {
                float spreadScale = 1f + (_playerWeapon.CurrentSpreadAngle * 8f);
                _crosshairRoot.style.scale = new Scale(new Vector2(spreadScale, spreadScale));
            }
        }

        private void UpdateMatchStatus()
        {
            if (_roundManager == null) return;

            if (_roundTimerText != null)
            {
                int minutes = Mathf.FloorToInt(_roundManager.RoundTimer / 60f);
                int seconds = Mathf.FloorToInt(_roundManager.RoundTimer % 60f);
                _roundTimerText.text = $"{minutes}:{seconds:00}";
            }

            if (_aliveCountText != null)
            {
                _aliveCountText.text = $"{_roundManager.AttackersAlive} vs {_roundManager.DefendersAlive}";
            }
        }

        private void HandleDamageTaken(float damage, bool isHeadshot, Vector3 hitPoint)
        {
            // Flash red damage arc indicator
            if (_damageArc != null)
            {
                _damageArc.style.display = DisplayStyle.Flex;
                _damageArcFadeTimer = 0.6f;
            }
        }

        private void UpdateDamageArcTimer()
        {
            if (_damageArcFadeTimer > 0f)
            {
                _damageArcFadeTimer -= Time.deltaTime;
                if (_damageArcFadeTimer <= 0f && _damageArc != null)
                {
                    _damageArc.style.display = DisplayStyle.None;
                }
            }
        }

        public void SetStatusEffect(bool visible, string statusName = "SLOWED")
        {
            if (_statusBadge == null) return;

            _statusBadge.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
            Label txt = _statusBadge.Q<Label>();
            if (txt != null) txt.text = statusName;
        }
    }
}
