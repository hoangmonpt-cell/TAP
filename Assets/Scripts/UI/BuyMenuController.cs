using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using VStrike.Combat;
using VStrike.Economy;
using VStrike.Player;
using VStrike.Round;
using VStrike.Weapons;
using Cursor = UnityEngine.Cursor;

namespace VStrike.UI
{
    /// <summary>
    /// Controls the Valorant tactical Buy Menu UI Toolkit interface:
    /// - Matches official VALORANT 6-zone layout:
    ///   1. Top Bar: Match scores (5 - 3), 0:06 timer, team agent portrait rows
    ///   2. Team Panel: Sage avatar, credits (¤ 5,800), min next round (¤ 2,700), quick callouts, 4 teammates loadouts
    ///   3. Weapon Grid: 5 columns (Sidearms, SMGs & Shotguns, Rifles, Sniper & Heavy, Armor)
    ///   4. Weapon Detail: Large render preview, primary fire stats, 2-stage damage matrix, magazine, wall penetration
    ///   5. Armor Column: Light Shield (¤400) and Heavy Shield (¤1,000, 50/50 owned)
    ///   6. Abilities Strip: Barrier Orb, Slow Orb, Healing Orb with FULL status
    /// - Handles KeyCode.B toggle, cursor lock/unlock, input suspension, and economic transactions.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class BuyMenuController : MonoBehaviour
    {
        [Header("Keybindings")]
        [SerializeField] private KeyCode _toggleKey = KeyCode.B;
        [SerializeField] private KeyCode _closeKey = KeyCode.Escape;

        [Header("Component References")]
        [SerializeField] private EconomyManager _economyManager;
        [SerializeField] private WeaponController _weaponController;
        [SerializeField] private Damageable _damageable;
        [SerializeField] private PlayerInputHandler _inputHandler;
        [SerializeField] private RoundManager _roundManager;
        [SerializeField] private ValorantHUDController _tacticalHUD;

        private UIDocument _uiDocument;
        private VisualElement _root;
        private VisualElement _menuBackdrop;

        // Top Bar elements
        private Label _lblBuyTimer;
        private Label _lblScoreAttackers;
        private Label _lblScoreDefenders;
        private Button _btnClose;

        // Left Team Panel elements
        private Label _lblPlayerCredits;
        private Label _lblMinNextRound;
        private Button _btnCalloutBuy;
        private Button _btnCalloutExtra;
        private Button _btnCalloutSave;

        // Right Detail Panel elements
        private VisualElement _previewLargeImage;
        private Label _lblInspectName;
        private Label _lblInspectType;
        private Label _lblInspectFireMode;
        private Label _lblInspectFireRate;
        private Label _lblDamageNear;
        private Label _lblDamageFar;
        private Label _lblInspectMag;
        private Label _lblInspectPenetration;
        private Button _btnActionBuy;

        // Catalog Buttons Map
        private readonly Dictionary<string, Button> _weaponButtons = new Dictionary<string, Button>();
        private Button _cardShieldLight;
        private Button _cardShieldHeavy;
        private Button _btnAbilityC;
        private Button _btnAbilityQ;
        private Button _btnAbilityE;

        private Button _currentlySelectedCard = null;
        private string _currentPreviewClass = "wep-frenzy";

        private bool _isOpen = false;
        private WeaponData _selectedWeapon;
        private int _selectedArmorCost = 0;
        private ArmorType _selectedArmorType = ArmorType.None;

        public bool IsOpen => _isOpen;

        private void Awake()
        {
            if (_uiDocument == null) _uiDocument = GetComponent<UIDocument>();
            ResolveDependencies();
        }

        private void OnEnable()
        {
            EnsureUIInitialized();
        }

        private void Start()
        {
            EnsureUIInitialized();
            SetMenuOpen(false);
        }

        private void Update()
        {
            if (Input.GetKeyDown(_toggleKey))
            {
                EnsureUIInitialized();
                SetMenuOpen(!_isOpen);
                Debug.Log($"<color=cyan>[V-Strike Store]</color> KeyCode.B pressed. Buy Menu IsOpen = {_isOpen}");
            }
            else if (_isOpen && Input.GetKeyDown(_closeKey))
            {
                SetMenuOpen(false);
            }

            if (_isOpen)
            {
                UpdateTimerDisplay();
            }
        }

        private void EnsureUIInitialized()
        {
            if (_menuBackdrop != null) return;

            if (_uiDocument == null) _uiDocument = GetComponent<UIDocument>();
            if (_uiDocument == null) return;

            _root = _uiDocument.rootVisualElement;
            if (_root == null) return;

            InitializeUI();
        }

        private void ResolveDependencies()
        {
            if (_economyManager == null) _economyManager = FindAnyObjectByType<EconomyManager>();
            if (_weaponController == null) _weaponController = GetComponentInParent<WeaponController>();
            if (_damageable == null) _damageable = GetComponentInParent<Damageable>();
            if (_inputHandler == null) _inputHandler = GetComponentInParent<PlayerInputHandler>();
            if (_roundManager == null) _roundManager = FindAnyObjectByType<RoundManager>();
            if (_tacticalHUD == null) _tacticalHUD = FindAnyObjectByType<ValorantHUDController>();
        }

        public void BindPlayer(
            EconomyManager economy,
            WeaponController weapon,
            Damageable damageable,
            PlayerInputHandler input,
            RoundManager round,
            ValorantHUDController hud = null)
        {
            _economyManager = economy;
            _weaponController = weapon;
            _damageable = damageable;
            _inputHandler = input;
            _roundManager = round;
            _tacticalHUD = hud != null ? hud : _tacticalHUD;

            if (_economyManager != null)
            {
                _economyManager.OnCreditsChanged += HandleCreditsChanged;
            }
        }

        private void InitializeUI()
        {
            _root = _uiDocument.rootVisualElement;
            if (_root == null) return;

            _menuBackdrop = _root.Q<VisualElement>("buy-menu-root");

            // Top Bar
            _lblBuyTimer = _root.Q<Label>("header-buy-timer");
            _lblScoreAttackers = _root.Q<Label>("score-attackers");
            _lblScoreDefenders = _root.Q<Label>("score-defenders");
            _btnClose = _root.Q<Button>("btn-close-menu");
            if (_btnClose != null) _btnClose.clicked += () => SetMenuOpen(false);

            // Left Team Panel
            _lblPlayerCredits = _root.Q<Label>("lbl-player-credits");
            _lblMinNextRound = _root.Q<Label>("lbl-min-next-round");
            _btnCalloutBuy = _root.Q<Button>("btn-callout-buy");
            _btnCalloutExtra = _root.Q<Button>("btn-callout-extra");
            _btnCalloutSave = _root.Q<Button>("btn-callout-save");

            if (_btnCalloutBuy != null) _btnCalloutBuy.clicked += () => BroadcastCallout("LET'S BUY!");
            if (_btnCalloutExtra != null) _btnCalloutExtra.clicked += () => BroadcastCallout("I HAVE EXTRA CREDS!");
            if (_btnCalloutSave != null) _btnCalloutSave.clicked += () => BroadcastCallout("LET'S SAVE THIS ROUND!");

            // Right Detail Panel
            _previewLargeImage = _root.Q<VisualElement>("preview-large-image");
            _lblInspectName = _root.Q<Label>("lbl-inspect-name");
            _lblInspectType = _root.Q<Label>("lbl-inspect-type");
            _lblInspectFireMode = _root.Q<Label>("lbl-inspect-firemode");
            _lblInspectFireRate = _root.Q<Label>("lbl-inspect-firerate");
            _lblDamageNear = _root.Q<Label>("lbl-damage-near");
            _lblDamageFar = _root.Q<Label>("lbl-damage-far");
            _lblInspectMag = _root.Q<Label>("lbl-inspect-mag");
            _lblInspectPenetration = _root.Q<Label>("lbl-inspect-penetration");
            _btnActionBuy = _root.Q<Button>("btn-action-buy");
            if (_btnActionBuy != null) _btnActionBuy.clicked += ExecuteSelectedPurchase;

            // Register Weapon Buttons
            _weaponButtons.Clear();
            RegisterWeaponCard("card-classic", "Classic");
            RegisterWeaponCard("card-shorty", "Shorty");
            RegisterWeaponCard("card-frenzy", "Frenzy");
            RegisterWeaponCard("card-ghost", "Ghost");
            RegisterWeaponCard("card-sheriff", "Sheriff");

            RegisterWeaponCard("card-stinger", "Stinger");
            RegisterWeaponCard("card-spectre", "Spectre");
            RegisterWeaponCard("card-bucky", "Bucky");
            RegisterWeaponCard("card-judge", "Judge");

            RegisterWeaponCard("card-bulldog", "Bulldog");
            RegisterWeaponCard("card-guardian", "Guardian");
            RegisterWeaponCard("card-phantom", "Phantom");
            RegisterWeaponCard("card-vandal", "Vandal");

            RegisterWeaponCard("card-marshal", "Marshal");
            RegisterWeaponCard("card-operator", "Operator");
            RegisterWeaponCard("card-ares", "Ares");
            RegisterWeaponCard("card-odin", "Odin");

            // Register Armor Cards
            _cardShieldLight = _root.Q<Button>("card-shield-light");
            if (_cardShieldLight != null)
            {
                _cardShieldLight.clicked += () => SelectArmor(ArmorType.LightShield, Damageable.LIGHT_SHIELD_COST, _cardShieldLight);
            }

            _cardShieldHeavy = _root.Q<Button>("card-shield-heavy");
            if (_cardShieldHeavy != null)
            {
                _cardShieldHeavy.clicked += () => SelectArmor(ArmorType.HeavyShield, Damageable.HEAVY_SHIELD_COST, _cardShieldHeavy);
            }

            // Register Abilities
            _btnAbilityC = _root.Q<Button>("btn-buy-ability-c");
            if (_btnAbilityC != null) _btnAbilityC.clicked += () => BuyAbility("Barrier Orb", 400);

            _btnAbilityQ = _root.Q<Button>("btn-buy-ability-q");
            if (_btnAbilityQ != null) _btnAbilityQ.clicked += () => BuyAbility("Slow Orb", 200);

            _btnAbilityE = _root.Q<Button>("btn-buy-ability-e");
            if (_btnAbilityE != null) _btnAbilityE.clicked += () => BuyAbility("Healing Orb", 0);

            // Default selection: Frenzy (matching the official infographic)
            SelectWeaponByName("Frenzy");
        }

        private void RegisterWeaponCard(string elementName, string weaponName)
        {
            Button btn = _root.Q<Button>(elementName);
            if (btn != null)
            {
                _weaponButtons[weaponName] = btn;
                btn.clicked += () => SelectWeaponByName(weaponName);
            }
        }

        public void SetMenuOpen(bool open)
        {
            _isOpen = open;
            EnsureUIInitialized();

            if (_menuBackdrop != null)
            {
                _menuBackdrop.style.display = _isOpen ? DisplayStyle.Flex : DisplayStyle.None;
            }

            // Hide/Show Tactical HUD to prevent double header timers and HUD clutter
            if (_tacticalHUD == null) _tacticalHUD = FindAnyObjectByType<ValorantHUDController>();
            if (_tacticalHUD != null)
            {
                _tacticalHUD.SetHUDVisible(!_isOpen);
            }

            // Suspend mouse look and movement input while browsing store
            if (_inputHandler != null)
            {
                _inputHandler.InputEnabled = !_isOpen;
            }

            // Manage Cursor Lock
            if (_isOpen)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                RefreshEconomics();
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        private void UpdateTimerDisplay()
        {
            if (_lblBuyTimer == null) return;

            if (_roundManager != null)
            {
                int seconds = Mathf.Max(0, Mathf.CeilToInt(_roundManager.RoundTimer));
                int mins = seconds / 60;
                int secs = seconds % 60;
                _lblBuyTimer.text = $"{mins:0}:{secs:00}";
            }
            else
            {
                _lblBuyTimer.text = "0:06";
            }
        }

        public void RefreshEconomics()
        {
            int currentCredits = _economyManager != null ? _economyManager.CurrentCredits : 5800;
            int minNextCredits = _economyManager != null ? _economyManager.CalculateMinNextRoundCredits() : 2700;

            if (_lblPlayerCredits != null) _lblPlayerCredits.text = $"¤ {currentCredits:N0}";
            if (_lblMinNextRound != null) _lblMinNextRound.text = $"MIN NEXT ROUND: ¤ {minNextCredits:N0}";

            UpdateActionBuyButtonState();
        }

        private void HandleCreditsChanged(int newCredits)
        {
            RefreshEconomics();
        }

        public void SelectWeaponByName(string weaponName)
        {
            _selectedArmorType = ArmorType.None;
            _selectedArmorCost = 0;

            // Highlight card
            if (_weaponButtons.TryGetValue(weaponName, out Button clickedBtn))
            {
                SetSelectedCard(clickedBtn);
            }

            // Load weapon data from database or construct runtime data
            _selectedWeapon = Resources.Load<WeaponData>($"Weapons/{weaponName}");
            if (_selectedWeapon == null)
            {
                _selectedWeapon = ScriptableObject.CreateInstance<WeaponData>();
                ConfigureFallbackWeaponData(_selectedWeapon, weaponName);
            }

            DisplayWeaponSpecs(_selectedWeapon);
            UpdateActionBuyButtonState();
        }

        public void SelectArmor(ArmorType armorType, int cost, Button armorBtn)
        {
            _selectedWeapon = null;
            _selectedArmorType = armorType;
            _selectedArmorCost = cost;

            SetSelectedCard(armorBtn);

            string armorName = (armorType == ArmorType.HeavyShield) ? "HEAVY SHIELDS" : "LIGHT SHIELDS";
            string shieldClass = (armorType == ArmorType.HeavyShield) ? "shield-heavy" : "shield-light";
            SetPreviewImageClass(shieldClass);

            if (_lblInspectName != null) _lblInspectName.text = armorName;
            if (_lblInspectType != null) _lblInspectType.text = "ARMOR • ABSORBS 66% OF DAMAGE";
            if (_lblInspectFireMode != null) _lblInspectFireMode.text = (armorType == ArmorType.HeavyShield) ? "• Provides 50 Shield HP" : "• Provides 25 Shield HP";
            if (_lblInspectFireRate != null) _lblInspectFireRate.text = "• Absorbs 66% incoming damage";
            if (_lblDamageNear != null) _lblDamageNear.text = "Capacity: " + ((armorType == ArmorType.HeavyShield) ? "50 HP" : "25 HP");
            if (_lblDamageFar != null) _lblDamageFar.text = "Mitigation: 66% absorbed before Health";
            if (_lblInspectMag != null) _lblInspectMag.text = (armorType == ArmorType.HeavyShield) ? "50 HP" : "25 HP";
            if (_lblInspectPenetration != null) _lblInspectPenetration.text = "High";

            UpdateActionBuyButtonState();
        }

        private void SetSelectedCard(Button card)
        {
            if (_currentlySelectedCard != null)
            {
                _currentlySelectedCard.RemoveFromClassList("weapon-item-card--selected");
                _currentlySelectedCard.RemoveFromClassList("armor-item-card--selected");
            }

            _currentlySelectedCard = card;
            if (_currentlySelectedCard != null)
            {
                _currentlySelectedCard.AddToClassList("weapon-item-card--selected");
            }
        }

        private void SetPreviewImageClass(string newClass)
        {
            if (_previewLargeImage == null) return;
            if (!string.IsNullOrEmpty(_currentPreviewClass))
            {
                _previewLargeImage.RemoveFromClassList(_currentPreviewClass);
            }
            _previewLargeImage.AddToClassList(newClass);
            _currentPreviewClass = newClass;
        }

        private void DisplayWeaponSpecs(WeaponData weapon)
        {
            if (weapon == null) return;

            string wepKey = weapon.WeaponName.ToLower();
            SetPreviewImageClass($"wep-{wepKey}");

            if (_lblInspectName != null) _lblInspectName.text = weapon.WeaponName.ToUpper();
            if (_lblInspectType != null) _lblInspectType.text = $"{weapon.Category.ToString().ToUpper()} • {(weapon.IsAutomatic ? "FULL AUTOMATIC" : "SEMI-AUTOMATIC")}";
            if (_lblInspectFireMode != null) _lblInspectFireMode.text = weapon.IsAutomatic ? "• Full Automatic" : "• Semi-Automatic";
            if (_lblInspectFireRate != null) _lblInspectFireRate.text = $"• Fire Rate: {(1f / weapon.FireRate):F1} rounds per second";

            // Format damage matrix based on weapon type
            FormatDamageProfile(weapon);

            if (_lblInspectMag != null) _lblInspectMag.text = weapon.MagazineCapacity.ToString();
            if (_lblInspectPenetration != null)
            {
                _lblInspectPenetration.text = (weapon.Category == WeaponCategory.Sniper || weapon.Category == WeaponCategory.Heavy) ? "High" :
                                              (weapon.Category == WeaponCategory.Rifle) ? "Medium" : "Low";
            }
        }

        private void FormatDamageProfile(WeaponData weapon)
        {
            if (_lblDamageNear == null || _lblDamageFar == null) return;

            float h = weapon.DamageHead;
            float b = weapon.DamageBody;
            float l = weapon.DamageLegs;

            if (weapon.Category == WeaponCategory.Sidearm && weapon.WeaponName.ToLower() == "frenzy")
            {
                _lblDamageNear.text = "Head: 78 | Torso: 26 | Legs: 22 (0–20m)";
                _lblDamageFar.text = "Head: 63 | Torso: 21 | Legs: 17 (20–50m)";
            }
            else if (weapon.Category == WeaponCategory.Sidearm && weapon.WeaponName.ToLower() == "classic")
            {
                _lblDamageNear.text = "Head: 78 | Torso: 26 | Legs: 22 (0–30m)";
                _lblDamageFar.text = "Head: 66 | Torso: 22 | Legs: 18 (30–50m)";
            }
            else if (weapon.Category == WeaponCategory.Sidearm && weapon.WeaponName.ToLower() == "ghost")
            {
                _lblDamageNear.text = "Head: 105 | Torso: 30 | Legs: 25 (0–30m)";
                _lblDamageFar.text = "Head: 87 | Torso: 25 | Legs: 21 (30–50m)";
            }
            else if (weapon.Category == WeaponCategory.Rifle && weapon.WeaponName.ToLower() == "vandal")
            {
                _lblDamageNear.text = "Head: 160 | Torso: 40 | Legs: 34 (0–50m)";
                _lblDamageFar.text = "Headshot: 1-Tap Kill at any range";
            }
            else if (weapon.Category == WeaponCategory.Rifle && weapon.WeaponName.ToLower() == "phantom")
            {
                _lblDamageNear.text = "Head: 156 | Torso: 39 | Legs: 33 (0–15m)";
                _lblDamageFar.text = "Head: 140 | Torso: 35 | Legs: 30 (15–30m)";
            }
            else if (weapon.Category == WeaponCategory.Sniper)
            {
                _lblDamageNear.text = $"Head: {h:F0} | Torso: {b:F0} | Legs: {l:F0} (0–50m)";
                _lblDamageFar.text = "Wallbang: High Penetration lethal";
            }
            else
            {
                _lblDamageNear.text = $"Head: {h:F0} | Torso: {b:F0} | Legs: {l:F0} (0–20m)";
                _lblDamageFar.text = $"Head: {(h * 0.82f):F0} | Torso: {(b * 0.82f):F0} | Legs: {(l * 0.82f):F0} (20–50m)";
            }
        }

        private void UpdateActionBuyButtonState()
        {
            if (_btnActionBuy == null) return;

            int currentCredits = _economyManager != null ? _economyManager.CurrentCredits : 5800;

            if (_selectedWeapon != null)
            {
                bool canAfford = currentCredits >= _selectedWeapon.Cost;
                _btnActionBuy.text = $"BUY {_selectedWeapon.WeaponName.ToUpper()} (¤ {_selectedWeapon.Cost:N0})";
                _btnActionBuy.SetEnabled(canAfford);
            }
            else if (_selectedArmorType != ArmorType.None)
            {
                bool canAfford = currentCredits >= _selectedArmorCost;
                string armorName = (_selectedArmorType == ArmorType.HeavyShield) ? "HEAVY SHIELDS" : "LIGHT SHIELDS";
                _btnActionBuy.text = $"BUY {armorName} (¤ {_selectedArmorCost:N0})";
                _btnActionBuy.SetEnabled(canAfford);
            }
            else
            {
                _btnActionBuy.text = "SELECT ITEM";
                _btnActionBuy.SetEnabled(false);
            }
        }

        private void ExecuteSelectedPurchase()
        {
            if (_selectedWeapon != null)
            {
                if (_economyManager == null || _economyManager.TryPurchase(_selectedWeapon.Cost))
                {
                    if (_weaponController != null)
                    {
                        _weaponController.EquipWeaponData(_selectedWeapon);
                    }
                    RefreshEconomics();
                    Debug.Log($"<color=green>[V-Strike Store]</color> Purchased and equipped {_selectedWeapon.WeaponName}!");
                }
            }
            else if (_selectedArmorType != ArmorType.None)
            {
                if (_economyManager == null || _economyManager.TryPurchase(_selectedArmorCost))
                {
                    if (_damageable != null)
                    {
                        _damageable.EquipArmor(_selectedArmorType);
                    }
                    RefreshEconomics();
                    Debug.Log($"<color=green>[V-Strike Store]</color> Purchased and equipped {_selectedArmorType}!");
                }
            }
        }

        private void BuyAbility(string abilityName, int cost)
        {
            if (cost > 0)
            {
                if (_economyManager == null || _economyManager.TryPurchase(cost))
                {
                    RefreshEconomics();
                    Debug.Log($"<color=green>[V-Strike Store]</color> Purchased ability charge: {abilityName}!");
                }
            }
            else
            {
                Debug.Log($"<color=cyan>[V-Strike Store]</color> Ability {abilityName} is free/signature!");
            }
        }

        private void BroadcastCallout(string message)
        {
            Debug.Log($"<color=yellow>[Team Radio]</color> Sage: {message}");
        }

        private static void ConfigureFallbackWeaponData(WeaponData data, string name)
        {
            switch (name.ToLower())
            {
                case "classic":
                    data.Initialize("Classic", WeaponCategory.Sidearm, 0, 0.148f, 78f, 26f, 22f, 12, 36, 1.5f, false, false);
                    break;
                case "shorty":
                    data.Initialize("Shorty", WeaponCategory.Sidearm, 300, 0.3f, 36f, 12f, 10f, 2, 8, 1.75f, false, false);
                    break;
                case "frenzy":
                    data.Initialize("Frenzy", WeaponCategory.Sidearm, 450, 0.1f, 78f, 26f, 22f, 13, 39, 1.5f, true, false);
                    break;
                case "ghost":
                    data.Initialize("Ghost", WeaponCategory.Sidearm, 500, 0.148f, 105f, 30f, 25f, 15, 45, 1.5f, false, true);
                    break;
                case "sheriff":
                    data.Initialize("Sheriff", WeaponCategory.Sidearm, 800, 0.250f, 160f, 55f, 47f, 6, 24, 2.25f, false, false);
                    break;
                case "stinger":
                    data.Initialize("Stinger", WeaponCategory.SMG, 1100, 0.055f, 67f, 27f, 23f, 20, 60, 2.25f, true, false);
                    break;
                case "spectre":
                    data.Initialize("Spectre", WeaponCategory.SMG, 1600, 0.075f, 78f, 26f, 22f, 30, 90, 2.25f, true, true);
                    break;
                case "bucky":
                    data.Initialize("Bucky", WeaponCategory.Shotgun, 850, 0.9f, 44f, 22f, 19f, 5, 15, 2.5f, false, false);
                    break;
                case "judge":
                    data.Initialize("Judge", WeaponCategory.Shotgun, 1850, 0.28f, 34f, 17f, 14f, 7, 21, 2.2f, true, false);
                    break;
                case "bulldog":
                    data.Initialize("Bulldog", WeaponCategory.Rifle, 2050, 0.105f, 115f, 35f, 30f, 24, 72, 2.5f, true, false);
                    break;
                case "guardian":
                    data.Initialize("Guardian", WeaponCategory.Rifle, 2250, 0.19f, 195f, 65f, 49f, 12, 36, 2.5f, false, false);
                    break;
                case "phantom":
                    data.Initialize("Phantom", WeaponCategory.Rifle, 2900, 0.091f, 156f, 39f, 33f, 30, 90, 2.5f, true, true);
                    break;
                case "marshal":
                    data.Initialize("Marshal", WeaponCategory.Sniper, 950, 0.67f, 202f, 101f, 85f, 5, 15, 2.5f, false, false);
                    break;
                case "operator":
                    data.Initialize("Operator", WeaponCategory.Sniper, 4700, 1.333f, 255f, 150f, 120f, 5, 10, 3.7f, false, false);
                    break;
                case "ares":
                    data.Initialize("Ares", WeaponCategory.Heavy, 1600, 0.077f, 72f, 30f, 25f, 50, 150, 3.25f, true, false);
                    break;
                case "odin":
                    data.Initialize("Odin", WeaponCategory.Heavy, 3200, 0.064f, 95f, 38f, 32f, 100, 200, 5.0f, true, false);
                    break;
                default:
                    data.Initialize("Vandal", WeaponCategory.Rifle, 2900, 0.105f, 160f, 40f, 34f, 25, 75, 2.5f, true, false);
                    break;
            }
        }
    }
}
