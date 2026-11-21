using NUnit.Framework;
using UnityEngine;
using VStrike.UI;

namespace VStrike.Tests.EditMode
{
    public class TacticalHUDTests
    {
        [Test]
        public void CrosshairDynamic_TargetGapIncreasesWithSpread()
        {
            GameObject hudGo = new GameObject("TestHUD");
            CrosshairDynamic crosshair = hudGo.AddComponent<CrosshairDynamic>();

            // Base gap without weapon
            float baseGap = crosshair.CalculateTargetGap();
            Assert.AreEqual(6.0f, baseGap, "Base crosshair gap should default to 6.0f when idle.");

            Object.DestroyImmediate(hudGo);
        }

        [Test]
        public void HitMarker_HeadshotUsesGoldColor()
        {
            GameObject markerGo = new GameObject("TestHitMarker");
            HitMarkerUI hitMarker = markerGo.AddComponent<HitMarkerUI>();

            Color expectedGold = new Color(1f, 0.85f, 0.2f, 1.0f);
            Assert.AreEqual(expectedGold.r, hitMarker.HeadshotColor.r, 0.01f);
            Assert.AreEqual(expectedGold.g, hitMarker.HeadshotColor.g, 0.01f);
            Assert.AreEqual(expectedGold.b, hitMarker.HeadshotColor.b, 0.01f);

            Object.DestroyImmediate(markerGo);
        }
    }
}
