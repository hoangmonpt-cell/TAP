using NUnit.Framework;
using UnityEngine;
using VStrike.Combat;
using VStrike.Player;
using VStrike.Weapons;

namespace VStrike.Tests
{
    [TestFixture]
    public class GunplaySpreadMathTests
    {
        private WeaponData _weaponData;
        private GameObject _targetObject;
        private Damageable _damageable;

        [SetUp]
        public void SetUp()
        {
            _weaponData = ScriptableObject.CreateInstance<WeaponData>();

            _targetObject = new GameObject("TestTarget");
            _damageable = _targetObject.AddComponent<Damageable>();
            _damageable.ResetVitals();
        }

        [TearDown]
        public void TearDown()
        {
            if (_weaponData != null) Object.DestroyImmediate(_weaponData);
            if (_targetObject != null) Object.DestroyImmediate(_targetObject);
        }

        [Test]
        public void WeaponData_SpreadAngle_IncreasesMonotonicallyWithMovement()
        {
            float idleSpread = _weaponData.GetSpreadAngle(VelocityState.Idle);
            float walkSpread = _weaponData.GetSpreadAngle(VelocityState.Walking);
            float runSpread = _weaponData.GetSpreadAngle(VelocityState.Running);
            float airSpread = _weaponData.GetSpreadAngle(VelocityState.Airborne);

            Assert.Less(idleSpread, walkSpread, "Idle spread must be tighter than walking spread.");
            Assert.Less(walkSpread, runSpread, "Walking spread must be tighter than running spread.");
            Assert.Less(runSpread, airSpread, "Running spread must be tighter than airborne spread.");
        }

        [Test]
        public void Damageable_ArmorAbsorption_AbsorbsSixtySixPercentDamage()
        {
            _damageable.EquipArmor(ArmorType.HeavyShield);
            float initialHealth = _damageable.CurrentHealth; // 100
            float initialArmor = _damageable.CurrentArmor;   // 50
            float incomingDamage = 36f; // Standard rifle body damage

            _damageable.ApplyDamage(incomingDamage, false, Vector3.zero, Vector3.up);

            float expectedArmorAbsorbed = incomingDamage * 0.66f; // 23.76
            float expectedHealthLost = incomingDamage - expectedArmorAbsorbed; // 12.24

            Assert.AreEqual(initialArmor - expectedArmorAbsorbed, _damageable.CurrentArmor, 0.05f);
            Assert.AreEqual(initialHealth - expectedHealthLost, _damageable.CurrentHealth, 0.05f);
            Assert.IsFalse(_damageable.IsDead);
        }

        [Test]
        public void Damageable_Headshot_InstantlyKillsTarget()
        {
            float headshotDamage = _weaponData.DamageHead; // 150

            _damageable.ApplyDamage(headshotDamage, true, Vector3.zero, Vector3.up);

            Assert.AreEqual(0f, _damageable.CurrentHealth, "150 damage must deplete 100 health even with armor.");
            Assert.IsTrue(_damageable.IsDead, "Entity must be dead after lethal headshot.");
        }

        [Test]
        public void HitboxComponent_RoutesDamageToTargetDamageable()
        {
            GameObject hitboxObj = new GameObject("HeadHitbox");
            hitboxObj.transform.SetParent(_targetObject.transform);
            HitboxComponent hitbox = hitboxObj.AddComponent<HitboxComponent>();
            hitbox.Initialize(HitboxType.Head, _damageable);

            // Simulate taking hit through hitbox component
            hitbox.TakeHit(150f, 36f, 28f, Vector3.zero, Vector3.up);

            Assert.IsTrue(_damageable.IsDead, "Head hitbox hit must route headshot damage to parent Damageable.");
            Object.DestroyImmediate(hitboxObj);
        }
    }
}
