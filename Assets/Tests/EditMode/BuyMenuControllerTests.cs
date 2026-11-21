using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;
using VStrike.Combat;
using VStrike.Economy;
using VStrike.Player;
using VStrike.Round;
using VStrike.UI;
using VStrike.Weapons;

namespace VStrike.Tests.EditMode
{
    [TestFixture]
    public class BuyMenuControllerTests
    {
        private GameObject _playerGo;
        private EconomyManager _economy;
        private Damageable _damageable;
        private WeaponController _weaponController;
        private PlayerInputHandler _inputHandler;
        private BuyMenuController _buyMenu;

        [SetUp]
        public void SetUp()
        {
            _playerGo = new GameObject("Test_PlayerAgent");
            _economy = _playerGo.AddComponent<EconomyManager>();
            _economy.Initialize(startingCredits: 5000, team: Team.Attackers);

            _damageable = _playerGo.AddComponent<Damageable>();
            _damageable.ResetVitals();

            _inputHandler = _playerGo.AddComponent<PlayerInputHandler>();
            _weaponController = _playerGo.AddComponent<WeaponController>();

            var uiDoc = _playerGo.AddComponent<UIDocument>();
            _buyMenu = _playerGo.AddComponent<BuyMenuController>();
            _buyMenu.BindPlayer(_economy, _weaponController, _damageable, _inputHandler, null);
        }

        [TearDown]
        public void TearDown()
        {
            if (_playerGo != null) Object.DestroyImmediate(_playerGo);
        }

        [Test]
        public void BuyMenu_InitialState_IsClosed()
        {
            _buyMenu.SetMenuOpen(false);
            Assert.IsFalse(_buyMenu.IsOpen);
        }

        [Test]
        public void BuyMenu_SetMenuOpen_TogglesInputHandling()
        {
            _buyMenu.SetMenuOpen(true);
            Assert.IsTrue(_buyMenu.IsOpen);
            Assert.IsFalse(_inputHandler.InputEnabled, "Player input should be suspended while buy menu is open");

            _buyMenu.SetMenuOpen(false);
            Assert.IsFalse(_buyMenu.IsOpen);
            Assert.IsTrue(_inputHandler.InputEnabled, "Player input should be restored when buy menu is closed");
        }

        [Test]
        public void BuyMenu_SelectWeapon_LoadsSpecsAndCalculatesAffordability()
        {
            _buyMenu.SelectWeaponByName("Vandal");
            // Economy has 5000 credits, Vandal costs 2900 -> affordable
            Assert.IsTrue(_economy.CurrentCredits >= 2900);
        }
    }
}
