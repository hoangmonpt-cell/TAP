using NUnit.Framework;
using UnityEngine;
using VStrike.Combat;
using VStrike.Economy;
using VStrike.Player;
using VStrike.Round;
using VStrike.Weapons;

namespace VStrike.Tests.EditMode
{
    [TestFixture]
    public class EconomyAndWeaponTests
    {
        private GameObject _holder;
        private EconomyManager _economy;
        private Damageable _damageable;

        [SetUp]
        public void SetUp()
        {
            _holder = new GameObject("Test_EconomyHolder");
            _economy = _holder.AddComponent<EconomyManager>();
            _economy.Initialize(startingCredits: 800, team: Team.Attackers);

            _damageable = _holder.AddComponent<Damageable>();
            _damageable.ResetVitals();
        }

        [TearDown]
        public void TearDown()
        {
            if (_holder != null)
            {
                Object.DestroyImmediate(_holder);
            }
        }

        [Test]
        public void Economy_InitialCredits_Is800()
        {
            Assert.AreEqual(800, _economy.CurrentCredits);
        }

        [Test]
        public void Economy_TryPurchase_Succeeds_WhenAffordable()
        {
            // Buy Ghost (500)
            bool result = _economy.TryPurchase(500);

            Assert.IsTrue(result);
            Assert.AreEqual(300, _economy.CurrentCredits);
        }

        [Test]
        public void Economy_TryPurchase_Fails_WhenInsufficientCredits()
        {
            // Try to buy Vandal (2900) with 800
            bool result = _economy.TryPurchase(2900);

            Assert.IsFalse(result);
            Assert.AreEqual(800, _economy.CurrentCredits);
        }

        [Test]
        public void Economy_KillAndSpikeRewards_CalculatedCorrectly()
        {
            _economy.RegisterKill(); // +200
            Assert.AreEqual(1000, _economy.CurrentCredits);

            _economy.RegisterSpikePlant(); // +300
            Assert.AreEqual(1300, _economy.CurrentCredits);
        }

        [Test]
        public void Economy_RoundWin_Awards3000_AndResetsLossStreak()
        {
            _economy.HandleRoundEnded(Team.Attackers, "Defenders eliminated");

            Assert.AreEqual(3800, _economy.CurrentCredits); // 800 + 3000
            Assert.AreEqual(0, _economy.ConsecutiveLosses);
        }

        [Test]
        public void Economy_RoundLoss_EscalatesStreakPayout()
        {
            // Loss 1: 1900
            _economy.HandleRoundEnded(Team.Defenders, "Spike defused");
            Assert.AreEqual(2700, _economy.CurrentCredits); // 800 + 1900
            Assert.AreEqual(1, _economy.ConsecutiveLosses);

            // Loss 2: 1900 + 500 = 2400
            _economy.HandleRoundEnded(Team.Defenders, "Spike defused");
            Assert.AreEqual(5100, _economy.CurrentCredits); // 2700 + 2400
            Assert.AreEqual(2, _economy.ConsecutiveLosses);

            // Loss 3: 1900 + 1000 = 2900 (cap)
            _economy.HandleRoundEnded(Team.Defenders, "Spike defused");
            Assert.AreEqual(8000, _economy.CurrentCredits); // 5100 + 2900
            Assert.AreEqual(3, _economy.ConsecutiveLosses);
        }

        [Test]
        public void Economy_Credits_NeverExceed9000Cap()
        {
            _economy.AddCredits(15000);
            Assert.AreEqual(9000, _economy.CurrentCredits);
        }

        [Test]
        public void Armor_LightShield_Absorbs66PercentDamage()
        {
            _damageable.EquipArmor(ArmorType.LightShield); // 25 Armor, 100 Health
            Assert.AreEqual(25f, _damageable.CurrentArmor);

            // Hit body with 30 damage
            // Armor absorbs 30 * 0.66 = 19.8
            // Remaining damage to health: 30 - 19.8 = 10.2
            _damageable.ApplyDamage(30f, isHeadshot: false, Vector3.zero, Vector3.up);

            Assert.AreEqual(5.2f, _damageable.CurrentArmor, 0.01f);
            Assert.AreEqual(89.8f, _damageable.CurrentHealth, 0.01f);
        }

        [Test]
        public void WeaponData_Vandal_CalculatesTTKAndDamageValues()
        {
            var vandal = ScriptableObject.CreateInstance<WeaponData>();
            vandal.Initialize("Vandal", WeaponCategory.Rifle, 2900, 0.105f, 160f, 40f, 34f, 25, 75);

            Assert.AreEqual(160f, vandal.DamageHead);
            Assert.AreEqual(40f, vandal.DamageBody);
            Assert.AreEqual(2900, vandal.Cost);
            Assert.AreEqual(0.003f, vandal.GetSpreadAngle(VelocityState.Idle), 0.001f);
            Assert.AreEqual(0.065f, vandal.GetSpreadAngle(VelocityState.Running), 0.001f);

            Object.DestroyImmediate(vandal);
        }
    }
}
