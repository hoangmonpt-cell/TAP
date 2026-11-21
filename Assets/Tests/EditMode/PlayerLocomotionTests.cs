using NUnit.Framework;
using UnityEngine;
using VStrike.Player;

namespace VStrike.Tests
{
    [TestFixture]
    public class PlayerLocomotionTests
    {
        private GameObject _playerObject;
        private FPSCamera _camera;
        private GameObject _cameraObject;

        [SetUp]
        public void SetUp()
        {
            _playerObject = new GameObject("TestPlayer");
            _cameraObject = new GameObject("TestCamera");
            _cameraObject.transform.SetParent(_playerObject.transform);

            _camera = _playerObject.AddComponent<FPSCamera>();
        }

        [TearDown]
        public void TearDown()
        {
            if (_playerObject != null)
            {
                Object.DestroyImmediate(_playerObject);
            }
        }

        [Test]
        public void FPSCamera_ProcessLookInput_ClampsPitchWithinBounds()
        {
            // Simulate extreme upward look
            for (int i = 0; i < 50; i++)
            {
                _camera.ProcessLookInput(0f, 100f);
            }

            Assert.LessOrEqual(_camera.CurrentPitch, 85f, "Pitch should be clamped at maximum 85 degrees.");
            Assert.GreaterOrEqual(_camera.CurrentPitch, -85f, "Pitch should not exceed minimum -85 degrees.");
        }

        [Test]
        public void FPSCamera_AddRecoil_OffsetsPitchAndClampsSafely()
        {
            float initialPitch = _camera.CurrentPitch;
            _camera.AddRecoil(3.5f, 0.5f);

            Assert.Greater(_camera.RecoilPitchOffset, 0f, "Recoil pitch offset should increase after AddRecoil.");
            Assert.LessOrEqual(_camera.RecoilPitchOffset, 15f, "Recoil pitch offset should be clamped at safe max 15 degrees.");
        }

        [Test]
        public void VelocityState_EnumValues_AreDistinct()
        {
            Assert.AreNotEqual(VelocityState.Idle, VelocityState.Walking);
            Assert.AreNotEqual(VelocityState.Walking, VelocityState.Running);
            Assert.AreNotEqual(VelocityState.Running, VelocityState.Airborne);
        }
    }
}
