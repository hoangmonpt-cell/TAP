using NUnit.Framework;
using UnityEngine;
using VStrike.Abilities;

namespace VStrike.Tests.EditMode
{
    public class AbilitiesBehaviorTests
    {
        [Test]
        public void SmokeSphere_LineOfSight_BlockedWhenDirectlyIntersecting()
        {
            GameObject smokeGo = new GameObject("TestSmoke");
            SmokeSphere smoke = smokeGo.AddComponent<SmokeSphere>();
            smokeGo.transform.position = new Vector3(0f, 0f, 10f); // Center of smoke at (0, 0, 10)

            // Radius is 4.5m
            Vector3 eyePos = new Vector3(0f, 0f, 0f);
            Vector3 targetPos = new Vector3(0f, 0f, 20f);

            bool isBlocked = SmokeSphere.IsLineOfSightBlocked(eyePos, targetPos);
            Assert.IsTrue(isBlocked, "Line of sight passing straight through smoke sphere center should be blocked.");

            Object.DestroyImmediate(smokeGo);
        }

        [Test]
        public void SmokeSphere_LineOfSight_ClearWhenOutsideRadius()
        {
            GameObject smokeGo = new GameObject("TestSmoke");
            SmokeSphere smoke = smokeGo.AddComponent<SmokeSphere>();
            smokeGo.transform.position = new Vector3(0f, 0f, 10f);

            // Ray passes far away at X = 15f (outside 4.5m radius)
            Vector3 eyePos = new Vector3(15f, 0f, 0f);
            Vector3 targetPos = new Vector3(15f, 0f, 20f);

            bool isBlocked = SmokeSphere.IsLineOfSightBlocked(eyePos, targetPos);
            Assert.IsFalse(isBlocked, "Line of sight passing far outside smoke radius should NOT be blocked.");

            Object.DestroyImmediate(smokeGo);
        }

        [Test]
        public void DashAbility_TwoKillsRechargeCooldown()
        {
            GameObject playerGo = new GameObject("TestPlayer");
            DashAbility dash = playerGo.AddComponent<DashAbility>();

            // Simulate immediate dash
            bool firstDash = dash.TryDash();
            Assert.IsTrue(firstDash, "Initial dash should be allowed.");
            Assert.IsTrue(dash.IsOnCooldown, "Dash should enter cooldown.");

            // Register 1 kill - still on cooldown
            dash.RegisterKill();
            Assert.IsTrue(dash.IsOnCooldown, "1 kill should not reset cooldown yet.");

            // Register 2nd kill - cooldown should reset
            dash.RegisterKill();
            Assert.IsFalse(dash.IsOnCooldown, "2 kills must reset the dash cooldown.");

            Object.DestroyImmediate(playerGo);
        }
    }
}
