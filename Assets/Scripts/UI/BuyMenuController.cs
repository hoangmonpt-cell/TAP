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
    /// - Listens for KeyCode.B to toggle menu during Buy Phase (or practice mode).
    /// - Controls Cursor Lock / Unlock and suspends Player movement/shooting while buying.
    /// - Dynamically displays player balance and minimum guaranteed next round credits.
    /// - Displays weapon categories (Sidearms, SMGs, Rifles, Snipers, Shields).
    /// - Inspects weapon details on click/hover (Fire Rate, TTK, Damage matrix, Wall Penetration).
    /// - Executes purchase transactions through EconomyManager, equips weapons and armor.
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

        // Header elements
        private Label _lblBuyTimer;
        private Button _btnClose;

        // Left panel elements
        private Label _lblPlayerCredits;
        private Label _lblMinNextRound;

        // Right inspector elements
        private Label _lblInspectName;
        private Label _lblInspectType;
        private Label _lblInspectFireRate;
        private Label _lblInspectMag;
        private Label _lblInspectReload;
        private Label _lblInspectPenetration;
        private Label _lblInspectHead;
        private Label _lblInspectBody;
        private Label _lblInspectLegs;
        private Button _btnActionBuy;

        // Catalog buttons
        private Button _cardClassic;
        private Button _cardGhost;
        private Button _cardSheriff;
        private Button _cardSpectre;
        private Button _cardVandal;
        private Button _cardPhantom;
        private Button _cardOperator;
        private Button _cardShieldLight;
        private Button _cardShieldHeavy;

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

            // Header
            _lblBuyTimer = _root.Q<Label>("header-buy-timer");
            _btnClose = _root.Q<Button>("btn-close-menu");
            if (_btnClose != null) _btnClose.clicked += () => SetMenuOpen(false);

            // Left Sidebar
            _lblPlayerCredits = _root.Q<Label>("lbl-player-credits");
            _lblMinNextRound = _root.Q<Label>("lbl-min-next-round");

            // Right Inspector
            _lblInspectName = _root.Q<Label>("lbl-inspect-name");
            _lblInspectType = _root.Q<Label>("lbl-inspect-type");
            _lblInspectFireRate = _root.Q<Label>("lbl-inspect-firerate");
            _lblInspectMag = _root.Q<Label>("lbl-inspect-mag");
            _lblInspectReload = _root.Q<Label>("lbl-inspect-reload");
            _lblInspectPenetration = _root.Q<Label>("lbl-inspect-penetration");
            _lblInspectHead = _root.Q<Label>("lbl-inspect-head");
            _lblInspectBody = _root.Q<Label>("lbl-inspect-body");
            _lblInspectLegs = _root.Q<Label>("lbl-inspect-legs");
            _btnActionBuy = _root.Q<Button>("btn-action-buy");
            if (_btnActionBuy != null) _btnActionBuy.clicked += ExecuteSelectedPurchase;

            // Hook up Weapon Cards
            _cardClassic = SetupWeaponButton("card-classic", "Classic", 0);
            _cardGhost = SetupWeaponButton("card-ghost", "Ghost", 500);
            _cardSheriff = SetupWeaponButton("card-sheriff", "Sheriff", 800);
            _cardSpectre = SetupWeaponButton("card-spectre", "Spectre", 1600);
            _cardVandal = SetupWeaponButton("card-vandal", "Vandal", 2900);
            _cardPhantom = SetupWeaponButton("card-phantom", "Phantom", 2900);
            _cardOperator = SetupWeaponButton("card-operator", "Operator", 4700);

            // Hook up Shields
            _cardShieldLight = _root.Q<Button>("card-shield-light");
            if (_cardShieldLight != null)
            {
                _cardShieldLight.clicked += () => SelectArmor(ArmorType.LightShield, Damageable.LIGHT_SHIELD_COST);
            }

            _cardShieldHeavy = _root.Q<Button>("card-shield-heavy");
            if (_cardShieldHeavy != null)
            {
                _cardShieldHeavy.clicked += () => SelectArmor(ArmorType.HeavyShield, Damageable.HEAVY_SHIELD_COST);
            }

            // Default selection: Vandal
            SelectWeaponByName("Vandal");
        }

        private Button SetupWeaponButton(string elementName, string weaponName, int cost)
        {
            Button btn = _root.Q<Button>(elementName);
            if (btn != null)
            {
                btn.clicked += () => SelectWeaponByName(weaponName);
            }
            return btn;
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
                _lblBuyTimer.text = "0:30";
            }
        }

        public void RefreshEconomics()
        {
            int currentCredits = _economyManager != null ? _economyManager.CurrentCredits : 800;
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

        public void SelectArmor(ArmorType armorType, int cost)
        {
            _selectedWeapon = null;
            _selectedArmorType = armorType;
            _selectedArmorCost = cost;

            if (_lblInspectName != null) _lblInspectName.text = (armorType == ArmorType.HeavyShield) ? "HEAVY SHIELD" : "LIGHT SHIELD";
            if (_lblInspectType != null) _lblInspectType.text = "BODY ARMOR • ABSORBS 66% DAMAGE";
            if (_lblInspectFireRate != null) _lblInspectFireRate.text = "N/A";
            if (_lblInspectMag != null) _lblInspectMag.text = (armorType == ArmorType.HeavyShield) ? "+50 HP" : "+25 HP";
            if (_lblInspectReload != null) _lblInspectReload.text = "Instant";
            if (_lblInspectPenetration != null) _lblInspectPenetration.text = "High Defense";
            if (_lblInspectHead != null) _lblInspectHead.text = "Absorbs 66%";
            if (_lblInspectBody != null) _lblInspectBody.text = "Absorbs 66%";
            if (_lblInspectLegs != null) _lblInspectLegs.text = "Absorbs 66%";

            UpdateActionBuyButtonState();
        }

        private void DisplayWeaponSpecs(WeaponData weapon)
        {
            if (weapon == null) return;

            if (_lblInspectName != null) _lblInspectName.text = weapon.WeaponName.ToUpper();
            if (_lblInspectType != null) _lblInspectType.text = $"{weapon.Category.ToString().ToUpper()} • {(weapon.IsAutomatic ? "FULL AUTOMATIC" : "SEMI-AUTOMATIC")}";
            if (_lblInspectFireRate != null) _lblInspectFireRate.text = $"{(1f / weapon.FireRate):F1} rounds/sec";
            if (_lblInspectMag != null) _lblInspectMag.text = $"{weapon.MagazineCapacity} rounds";
            if (_lblInspectReload != null) _lblInspectReload.text = $"{weapon.ReloadDuration:F1} sec";
            if (_lblInspectPenetration != null) _lblInspectPenetration.text = (weapon.Category == WeaponCategory.Sniper) ? "High" : "Medium";
            if (_lblInspectHead != null) _lblInspectHead.text = $"{weapon.DamageHead:F0} HP";
            if (_lblInspectBody != null) _lblInspectBody.text = $"{weapon.DamageBody:F0} HP";
            if (_lblInspectLegs != null) _lblInspectLegs.text = $"{weapon.DamageLegs:F0} HP";
        }

        private void UpdateActionBuyButtonState()
        {
            if (_btnActionBuy == null) return;

            int currentCredits = _economyManager != null ? _economyManager.CurrentCredits : 800;

            if (_selectedWeapon != null)
            {
                bool canAfford = currentCredits >= _selectedWeapon.Cost;
                _btnActionBuy.text = $"BUY {_selectedWeapon.WeaponName.ToUpper()} (¤ {_selectedWeapon.Cost:N0})";
                _btnActionBuy.SetEnabled(canAfford);
            }
            else if (_selectedArmorType != ArmorType.None)
            {
                bool canAfford = currentCredits >= _selectedArmorCost;
                string armorName = (_selectedArmorType == ArmorType.HeavyShield) ? "HEAVY SHIELD" : "LIGHT SHIELD";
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

        private static void ConfigureFallbackWeaponData(WeaponData data, string name)
        {
            switch (name.ToLower())
            {
                case "classic":
                    data.Initialize("Classic", WeaponCategory.Sidearm, 0, 0.148f, 78f, 26f, 22f, 12, 36, 1.5f, false, false);
                    break;
                case "ghost":
                    data.Initialize("Ghost", WeaponCategory.Sidearm, 500, 0.148f, 105f, 30f, 25f, 15, 45, 1.5f, false, true);
                    break;
                case "sheriff":
                    data.Initialize("Sheriff", WeaponCategory.Sidearm, 800, 0.250f, 160f, 55f, 47f, 6, 24, 2.25f, false, false);
                    break;
                case "spectre":
                    data.Initialize("Spectre", WeaponCategory.SMG, 1600, 0.075f, 78f, 26f, 22f, 30, 90, 2.25f, true, true);
                    break;
                case "phantom":
                    data.Initialize("Phantom", WeaponCategory.Rifle, 2900, 0.091f, 156f, 39f, 33f, 30, 90, 2.5f, true, true);
                    break;
                case "operator":
                    data.Initialize("Operator", WeaponCategory.Sniper, 4700, 1.333f, 255f, 150f, 120f, 5, 10, 3.7f, false, false);
                    break;
                default:
                    data.Initialize("Vandal", WeaponCategory.Rifle, 2900, 0.105f, 160f, 40f, 34f, 25, 75, 2.5f, true, false);
                    break;
            }
        }
    }
}
