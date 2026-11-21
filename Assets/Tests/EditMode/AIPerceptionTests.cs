using NUnit.Framework;
using UnityEngine;
using VStrike.AI;
using VStrike.Abilities;

namespace VStrike.Tests.EditMode
{
    public class AIPerceptionTests
    {
        [Test]
        public void Perception_TargetDirectlyAheadWithinRange_IsVisible()
        {
            GameObject botGo = new GameObject("TestBot");
            AIPerception perception = botGo.AddComponent<AIPerception>();
            botGo.transform.position = Vector3.zero;
            botGo.transform.forward = Vector3.forward;

            Vector3 enemyPos = new Vector3(0f, 0f, 15f); // 15m ahead, within 35m range and 110 deg cone

            bool canSee = perception.CanSeeTarget(enemyPos);
            Assert.IsTrue(canSee, "Target directly ahead within 35m should be clearly visible.");

            Object.DestroyImmediate(botGo);
        }

        [Test]
        public void Perception_TargetBehindBot_IsNotVisible()
        {
            GameObject botGo = new GameObject("TestBot");
            AIPerception perception = botGo.AddComponent<AIPerception>();
            botGo.transform.position = Vector3.zero;
            botGo.transform.forward = Vector3.forward;

            Vector3 enemyBehind = new Vector3(0f, 0f, -10f); // 180 degrees behind

            bool canSee = perception.CanSeeTarget(enemyBehind);
            Assert.IsFalse(canSee, "Target behind the bot must be outside 110-degree FOV cone.");

            Object.DestroyImmediate(botGo);
        }

        [Test]
        public void Perception_TargetBeyondMaxDistance_IsNotVisible()
        {
            GameObject botGo = new GameObject("TestBot");
            AIPerception perception = botGo.AddComponent<AIPerception>();
            botGo.transform.position = Vector3.zero;
            botGo.transform.forward = Vector3.forward;

            Vector3 enemyTooFar = new Vector3(0f, 0f, 40f); // 40m away > 35m view distance

            bool canSee = perception.CanSeeTarget(enemyTooFar);
            Assert.IsFalse(canSee, "Target beyond 35m view distance should not be visible.");

            Object.DestroyImmediate(botGo);
        }

        [Test]
        public void Perception_ActiveSmokeObstructsVision()
        {
            GameObject botGo = new GameObject("TestBot");
            AIPerception perception = botGo.AddComponent<AIPerception>();
            botGo.transform.position = Vector3.zero;
            botGo.transform.forward = Vector3.forward;

            // Spawn smoke sphere directly between bot and enemy
            GameObject smokeGo = new GameObject("TestSmoke");
            SmokeSphere smoke = smokeGo.AddComponent<SmokeSphere>();
            smokeGo.transform.position = new Vector3(0f, 0f, 10f); // smoke at 10m

            Vector3 enemyPos = new Vector3(0f, 0f, 20f); // enemy at 20m

            bool canSee = perception.CanSeeTarget(enemyPos);
            Assert.IsFalse(canSee, "Vision must be completely blocked by intervening active SmokeSphere.");

            Object.DestroyImmediate(smokeGo);
            Object.DestroyImmediate(botGo);
        }
    }
}
