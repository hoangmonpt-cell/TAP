using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace VStrike.UI
{
    /// <summary>
    /// Master UI Toolkit Controller for V-Strike Main Menu & Play Lobby:
    /// - 01 Top Navigation Bar (Play, Agents, Career, Battlepass, Collection, Store, Currencies)
    /// - 02 Left Game Mode Panel (ModeBanner, Practice, PartyCode, PartyPrivacy, LeaveParty)
    /// - 03 Central Party Area (5-slot chevron layout, Player Card, Ready Status)
    /// - 04 Matchmaking CTA (Find Match, Queue Timer, Cancel, Scene Transition)
    /// - 05 Right News Panel (Featured Skins, Glitch Challenge, VCT News, Patch Notes)
    /// - 06 Social Toolbar (Friend presence, Voice, Chat)
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class MainMenuController : MonoBehaviour
    {
        [Header("Scene Transition Target")]
        [SerializeField] private string _tacticalGameScene = "AscentTacticalMap";

        [Header("Player Profile")]
        [SerializeField] private string _playerName = "Weve";
        [SerializeField] private string _playerTag = "#UwU";
        [SerializeField] private int _playerLevel = 81;
        [SerializeField] private int _valorantPoints = 7802;
        [SerializeField] private int _radianitePoints = 40;
        [SerializeField] private int _notificationCount = 362;

        private UIDocument _uiDocument;
        private VisualElement _root;

        // Top Navigation Elements
        private Button _btnNavPlay;
        private Button _btnNavAgents;
        private Button _btnNavCareer;
        private Button _btnNavBattlepass;
        private Button _btnNavCollection;
        private Button _btnNavStore;
        private List<Button> _allNavTabs = new List<Button>();

        // Currency & Resource Labels
        private Label _lblValPoints;
        private Label _lblRadPoints;
        private Label _lblNotifCount;

        // Left Panel Elements
        private VisualElement _modeBannerCard;
        private Label _lblModeTitle;
        private Button _btnPracticeRange;
        private Button _btnPartyCode;
        private Button _btnPartyPrivacy;
        private Label _lblPartyPrivacy;
        private Button _btnLeaveParty;
        private Label _lblPartyStatus;

        // Central Party & Matchmaking
        private VisualElement _partySlot1;
        private VisualElement _partySlot2;
        private VisualElement _playerCardCenter;
        private VisualElement _partySlot4;
        private VisualElement _partySlot5;
        private Label _lblPlayerName;
        private Label _lblPlayerTag;

        private Button _btnFindMatch;
        private Label _lblQueueTimer;

        // Right News Elements
        private VisualElement _cardNewsFeatured;
        private VisualElement _cardNewsChallenge;
        private VisualElement _cardNewsVct;
        private VisualElement _cardNewsPatch;

        // Social Elements
        private Label _lblOnlineFriendsCount;

        // Modal Elements
        private VisualElement _partyInviteModal;
        private Button _btnModalAddBot;
        private Button _btnModalClose;

        // State Machine
        private bool _isPartyOpen = false;
        private bool _isSearchingMatch = false;
        private float _matchmakingTimer = 0f;
        private Coroutine _matchmakingCoroutine;
        private int _currentPartyCount = 1;

        private readonly string[] _gameModes = { "ĐẤU THƯỜNG", "SINH TỬ", "ĐẶT BOM NHANH", "CHIẾM CĂN CỨ" };
        private int _currentModeIndex = 0;

        public bool IsSearchingMatch => _isSearchingMatch;
        public int PartyCount => _currentPartyCount;

        private void Awake()
        {
            _uiDocument = GetComponent<UIDocument>();
        }

        private void Start()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "-captureScreenshot" && i + 1 < args.Length)
                {
                    string outPath = args[i + 1];
                    StartCoroutine(CaptureScreenshotRoutine(outPath));
                    break;
                }
            }
        }

        private IEnumerator CaptureScreenshotRoutine(string path)
        {
            yield return new WaitForSeconds(1.0f);
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(path);
            Debug.Log($"[MainMenuController] Captured screenshot to: {path}");
            yield return new WaitForSeconds(0.5f);
            Application.Quit();
        }

        private void OnEnable()
        {
            InitializeUI();
        }

        public void InitializeUI()
        {
            if (_uiDocument == null) _uiDocument = GetComponent<UIDocument>();
            if (_uiDocument == null) return;

            _root = _uiDocument.rootVisualElement;
            if (_root == null) return;

            BindElements();
            RegisterCallbacks();
            RefreshPlayerProfile();
        }

        private void BindElements()
        {
            // Top Nav Tabs
            _btnNavPlay = _root.Q<Button>("btn-nav-play");
            _btnNavAgents = _root.Q<Button>("btn-nav-agents");
            _btnNavCareer = _root.Q<Button>("btn-nav-career");
            _btnNavBattlepass = _root.Q<Button>("btn-nav-battlepass");
            _btnNavCollection = _root.Q<Button>("btn-nav-collection");
            _btnNavStore = _root.Q<Button>("btn-nav-store");

            _allNavTabs.Clear();
            if (_btnNavPlay != null) _allNavTabs.Add(_btnNavPlay);
            if (_btnNavAgents != null) _allNavTabs.Add(_btnNavAgents);
            if (_btnNavCareer != null) _allNavTabs.Add(_btnNavCareer);
            if (_btnNavBattlepass != null) _allNavTabs.Add(_btnNavBattlepass);
            if (_btnNavCollection != null) _allNavTabs.Add(_btnNavCollection);
            if (_btnNavStore != null) _allNavTabs.Add(_btnNavStore);

            // Currencies
            _lblValPoints = _root.Q<Label>("lbl-val-points");
            _lblRadPoints = _root.Q<Label>("lbl-rad-points");
            _lblNotifCount = _root.Q<Label>("lbl-notif-count");

            // Left Panel
            _modeBannerCard = _root.Q<VisualElement>("mode-banner-card");
            _btnPracticeRange = _root.Q<Button>("btn-practice-range");
            _btnPartyCode = _root.Q<Button>("btn-party-code");
            _btnPartyPrivacy = _root.Q<Button>("btn-party-privacy");
            _lblPartyPrivacy = _root.Q<Label>("lbl-party-privacy");
            _btnLeaveParty = _root.Q<Button>("btn-leave-party");
            _lblPartyStatus = _root.Q<Label>("lbl-party-status");

            // Center Party Area
            _partySlot1 = _root.Q<VisualElement>("party-slot-1");
            _partySlot2 = _root.Q<VisualElement>("party-slot-2");
            _playerCardCenter = _root.Q<VisualElement>("player-card-center");
            _partySlot4 = _root.Q<VisualElement>("party-slot-4");
            _partySlot5 = _root.Q<VisualElement>("party-slot-5");
            _lblPlayerName = _root.Q<Label>("lbl-player-name");
            _lblPlayerTag = _root.Q<Label>("lbl-player-tag");

            // Matchmaking
            _btnFindMatch = _root.Q<Button>("btn-find-match");
            _lblQueueTimer = _root.Q<Label>("lbl-queue-timer");

            // Right News
            _cardNewsFeatured = _root.Q<VisualElement>("card-news-featured");
            _cardNewsChallenge = _root.Q<VisualElement>("card-news-challenge");
            _cardNewsVct = _root.Q<VisualElement>("card-news-vct");
            _cardNewsPatch = _root.Q<VisualElement>("card-news-patch");

            // Social
            _lblOnlineFriendsCount = _root.Q<Label>("lbl-online-friends-count");

            // Modal
            _partyInviteModal = _root.Q<VisualElement>("party-invite-modal");
            _btnModalAddBot = _root.Q<Button>("btn-modal-add-bot");
            _btnModalClose = _root.Q<Button>("btn-modal-close");
        }

        private void RegisterCallbacks()
        {
            // Nav Tabs
            foreach (var tab in _allNavTabs)
            {
                if (tab != null)
                {
                    tab.clicked += () => SelectNavTab(tab);
                }
            }

            // Mode Selection
            if (_modeBannerCard != null)
            {
                _modeBannerCard.RegisterCallback<ClickEvent>(evt => CycleGameMode());
            }

            // Left Actions
            if (_btnPracticeRange != null)
            {
                _btnPracticeRange.clicked += OnClickPracticeRange;
            }

            if (_btnPartyCode != null)
            {
                _btnPartyCode.clicked += OpenPartyInviteModal;
            }

            if (_btnPartyPrivacy != null)
            {
                _btnPartyPrivacy.clicked += TogglePartyPrivacy;
            }

            if (_btnLeaveParty != null)
            {
                _btnLeaveParty.clicked += ResetPartyToSolo;
            }

            // Party Slots click to invite
            RegisterSlotInviteCallback(_partySlot1, 1);
            RegisterSlotInviteCallback(_partySlot2, 2);
            RegisterSlotInviteCallback(_partySlot4, 4);
            RegisterSlotInviteCallback(_partySlot5, 5);

            // Matchmaking
            if (_btnFindMatch != null)
            {
                _btnFindMatch.clicked += ToggleMatchmaking;
            }

            // Modal
            if (_btnModalAddBot != null)
            {
                _btnModalAddBot.clicked += AddTeammateToParty;
            }

            if (_btnModalClose != null)
            {
                _btnModalClose.clicked += ClosePartyInviteModal;
            }
        }

        private void RegisterSlotInviteCallback(VisualElement slot, int slotIndex)
        {
            if (slot == null) return;
            slot.RegisterCallback<ClickEvent>(evt =>
            {
                OpenPartyInviteModal();
            });
        }

        private void SelectNavTab(Button selectedTab)
        {
            foreach (var tab in _allNavTabs)
            {
                if (tab != null)
                {
                    tab.RemoveFromClassList("active");
                }
            }

            if (selectedTab != null)
            {
                selectedTab.AddToClassList("active");
                Debug.Log($"[MainMenuController] Switched to tab: {selectedTab.text}");
            }
        }

        private void CycleGameMode()
        {
            _currentModeIndex = (_currentModeIndex + 1) % _gameModes.Length;
            string newMode = _gameModes[_currentModeIndex];
            
            var modeTitleLabel = _modeBannerCard?.Q<Label>(className: "mode-title-text");
            if (modeTitleLabel != null)
            {
                modeTitleLabel.text = newMode;
            }
            Debug.Log($"[MainMenuController] Selected Game Mode: {newMode}");
        }

        private void TogglePartyPrivacy()
        {
            _isPartyOpen = !_isPartyOpen;
            if (_lblPartyPrivacy != null)
            {
                _lblPartyPrivacy.text = _isPartyOpen ? "TỔ ĐỘI: MỞ" : "TỔ ĐỘI: ĐÓNG";
            }
            Debug.Log($"[MainMenuController] Party Privacy set to: {(_isPartyOpen ? "OPEN" : "CLOSED")}");
        }

        public void OpenPartyInviteModal()
        {
            if (_partyInviteModal != null)
            {
                _partyInviteModal.style.display = DisplayStyle.Flex;
            }
        }

        public void ClosePartyInviteModal()
        {
            if (_partyInviteModal != null)
            {
                _partyInviteModal.style.display = DisplayStyle.None;
            }
        }

        public void AddTeammateToParty()
        {
            if (_currentPartyCount >= 5) return;
            _currentPartyCount++;

            // Update slot visuals
            VisualElement targetSlot = null;
            if (_currentPartyCount == 2) targetSlot = _partySlot2;
            else if (_currentPartyCount == 3) targetSlot = _partySlot4;
            else if (_currentPartyCount == 4) targetSlot = _partySlot1;
            else if (_currentPartyCount == 5) targetSlot = _partySlot5;

            if (targetSlot != null)
            {
                var body = targetSlot.Q(className: "slot-shield-body");
                if (body != null)
                {
                    body.Clear();
                    // Add filled teammate card
                    var teammatePill = new VisualElement();
                    teammatePill.style.width = Length.Percent(90);
                    teammatePill.style.height = Length.Percent(70);
                    teammatePill.style.backgroundColor = new Color(0.12f, 0.20f, 0.28f, 0.85f);
                    teammatePill.style.borderTopWidth = 1;
                    teammatePill.style.borderRightWidth = 1;
                    teammatePill.style.borderBottomWidth = 1;
                    teammatePill.style.borderLeftWidth = 1;
                    Color bCol = new Color(0.22f, 0.90f, 0.82f, 0.6f);
                    teammatePill.style.borderTopColor = bCol;
                    teammatePill.style.borderRightColor = bCol;
                    teammatePill.style.borderBottomColor = bCol;
                    teammatePill.style.borderLeftColor = bCol;
                    teammatePill.style.alignItems = Align.Center;
                    teammatePill.style.justifyContent = Justify.Center;

                    var nameLbl = new Label($"Agent {_currentPartyCount}");
                    nameLbl.style.color = Color.white;
                    nameLbl.style.unityFontStyleAndWeight = FontStyle.Bold;
                    nameLbl.style.fontSize = 11;
                    teammatePill.Add(nameLbl);

                    var readyLbl = new Label("SẴN SÀNG");
                    readyLbl.style.color = new Color(0.22f, 0.90f, 0.82f);
                    readyLbl.style.fontSize = 9;
                    readyLbl.style.unityFontStyleAndWeight = FontStyle.Bold;
                    teammatePill.Add(readyLbl);

                    body.Add(teammatePill);
                }
            }

            UpdatePartyStatusText();
            ClosePartyInviteModal();
            Debug.Log($"[MainMenuController] Teammate added! Party size: {_currentPartyCount}/5");
        }

        public void ResetPartyToSolo()
        {
            _currentPartyCount = 1;
            ResetSlotToEmpty(_partySlot1);
            ResetSlotToEmpty(_partySlot2);
            ResetSlotToEmpty(_partySlot4);
            ResetSlotToEmpty(_partySlot5);
            UpdatePartyStatusText();
            Debug.Log("[MainMenuController] Party reset to solo (1/5).");
        }

        private void ResetSlotToEmpty(VisualElement slot)
        {
            if (slot == null) return;
            var body = slot.Q(className: "slot-shield-body");
            if (body != null)
            {
                body.Clear();
                var plusContainer = new VisualElement();
                plusContainer.AddToClassList("slot-plus-container");
                var plusIcon = new VisualElement();
                plusIcon.AddToClassList("slot-plus-icon");
                plusContainer.Add(plusIcon);
                body.Add(plusContainer);
            }
        }

        private void UpdatePartyStatusText()
        {
            if (_lblPartyStatus != null)
            {
                _lblPartyStatus.text = $"Tổ đội: {_currentPartyCount}/5 • Trưởng nhóm";
            }
        }

        public void ToggleMatchmaking()
        {
            if (_isSearchingMatch)
            {
                CancelMatchmaking();
            }
            else
            {
                StartMatchmaking();
            }
        }

        public void StartMatchmaking()
        {
            _isSearchingMatch = true;
            _matchmakingTimer = 0f;

            if (_btnFindMatch != null)
            {
                _btnFindMatch.text = "HỦY TÌM TRẬN";
                _btnFindMatch.AddToClassList("searching");
            }

            if (_lblQueueTimer != null)
            {
                _lblQueueTimer.style.display = DisplayStyle.Flex;
                _lblQueueTimer.text = "ĐANG TÌM TRẬN... [00:00]";
            }

            if (_matchmakingCoroutine != null) StopCoroutine(_matchmakingCoroutine);
            _matchmakingCoroutine = StartCoroutine(MatchmakingLoop());
            Debug.Log("[MainMenuController] Matchmaking started...");
        }

        public void CancelMatchmaking()
        {
            _isSearchingMatch = false;
            if (_matchmakingCoroutine != null)
            {
                StopCoroutine(_matchmakingCoroutine);
                _matchmakingCoroutine = null;
            }

            if (_btnFindMatch != null)
            {
                _btnFindMatch.text = "TÌM TRẬN";
                _btnFindMatch.RemoveFromClassList("searching");
            }

            if (_lblQueueTimer != null)
            {
                _lblQueueTimer.style.display = DisplayStyle.None;
            }
            Debug.Log("[MainMenuController] Matchmaking cancelled.");
        }

        private IEnumerator MatchmakingLoop()
        {
            while (_isSearchingMatch)
            {
                yield return new WaitForSeconds(1.0f);
                _matchmakingTimer += 1.0f;
                int mins = Mathf.FloorToInt(_matchmakingTimer / 60f);
                int secs = Mathf.FloorToInt(_matchmakingTimer % 60f);

                if (_lblQueueTimer != null)
                {
                    _lblQueueTimer.text = $"ĐANG TÌM TRẬN... [{mins:00}:{secs:00}]";
                }

                // Auto-match after 4 seconds for simulation demonstration
                if (_matchmakingTimer >= 4.0f)
                {
                    OnMatchFound();
                    yield break;
                }
            }
        }

        private void OnMatchFound()
        {
            _isSearchingMatch = false;
            if (_lblQueueTimer != null)
            {
                _lblQueueTimer.text = "ĐÃ TÌM THẤY TRẬN! ĐANG TẢI BẢN ĐỒ...";
            }

            if (_btnFindMatch != null)
            {
                _btnFindMatch.text = "TRẬN ĐẤU SẴN SÀNG";
            }

            Debug.Log("[MainMenuController] MATCH FOUND! Loading tactical map...");
            StartCoroutine(LoadTacticalSceneDelay());
        }

        private IEnumerator LoadTacticalSceneDelay()
        {
            yield return new WaitForSeconds(1.5f);
            if (!string.IsNullOrEmpty(_tacticalGameScene))
            {
                if (Application.CanStreamedLevelBeLoaded(_tacticalGameScene))
                {
                    SceneManager.LoadScene(_tacticalGameScene);
                }
                else
                {
                    Debug.LogWarning($"[MainMenuController] Scene '{_tacticalGameScene}' is not in Build Settings or cannot be loaded.");
                }
            }
        }

        private void OnClickPracticeRange()
        {
            Debug.Log("[MainMenuController] Entering Practice Range (Trường Bắn)...");
            if (Application.CanStreamedLevelBeLoaded(_tacticalGameScene))
            {
                SceneManager.LoadScene(_tacticalGameScene);
            }
        }

        public void RefreshPlayerProfile()
        {
            if (_lblPlayerName != null) _lblPlayerName.text = _playerName;
            if (_lblPlayerTag != null) _lblPlayerTag.text = _playerTag;
            if (_lblValPoints != null) _lblValPoints.text = $"{_valorantPoints:N0}";
            if (_lblRadPoints != null) _lblRadPoints.text = $"{_radianitePoints}";
            if (_lblNotifCount != null) _lblNotifCount.text = $"{_notificationCount}";
            UpdatePartyStatusText();
        }
    }
}
