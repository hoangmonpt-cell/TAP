using NUnit.Framework;
using UnityEngine;
using VStrike.Player;
using VStrike.Weapons;

namespace VStrike.Tests.EditMode
{
    [TestFixture]
    public class FPSWeaponViewmodelTests
    {
        private GameObject _cameraGo;
        private GameObject _viewmodelGo;
        private FPSWeaponViewmodel _viewmodel;
        private Camera _camera;

        [SetUp]
        public void SetUp()
        {
            _cameraGo = new GameObject("Test_FPSCamera");
            _camera = _cameraGo.AddComponent<Camera>();
            _camera.fieldOfView = 80f;

            _viewmodelGo = new GameObject("FPS_Weapon_Viewmodel");
            _viewmodelGo.transform.parent = _cameraGo.transform;
            _viewmodel = _viewmodelGo.AddComponent<FPSWeaponViewmodel>();
        }

        [TearDown]
        public void TearDown()
        {
            if (_viewmodelGo != null) Object.DestroyImmediate(_viewmodelGo);
            if (_cameraGo != null) Object.DestroyImmediate(_cameraGo);
        }

        [Test]
        public void Viewmodel_DefaultStarterTransform_MatchesValorantReferenceSpecification()
        {
            // Calibrated raised viewmodel for tactical FPS
            // localPosition: (0.245, -0.145, 0.55)
            // localEulerAngles: (-3.5, -6.5, 1.0)
            Assert.AreEqual(0.245f, _viewmodel.DefaultLocalPosition.x, 0.001f);
            Assert.AreEqual(-0.145f, _viewmodel.DefaultLocalPosition.y, 0.001f);
            Assert.AreEqual(0.55f, _viewmodel.DefaultLocalPosition.z, 0.001f);

            Assert.AreEqual(-3.5f, _viewmodel.DefaultLocalEuler.x, 0.001f);
            Assert.AreEqual(-6.5f, _viewmodel.DefaultLocalEuler.y, 0.001f);
            Assert.AreEqual(1.0f, _viewmodel.DefaultLocalEuler.z, 0.001f);
        }

        [Test]
        public void Viewmodel_ScreenProjection_PlacesWeaponInLowerRightQuadrant()
        {
            // Set resting position
            _viewmodelGo.transform.localPosition = _viewmodel.DefaultLocalPosition;
            _viewmodelGo.transform.localEulerAngles = _viewmodel.DefaultLocalEuler;

            // Project 3D point to viewport coordinates (0..1 where 0.5, 0.5 is screen center)
            Vector3 viewportPos = _camera.WorldToViewportPoint(_viewmodelGo.transform.position);

            // X must be in right quadrant (> 0.5)
            Assert.Greater(viewportPos.x, 0.5f, "Viewmodel X should be in the right half of the screen");
            // Y must be in lower quadrant (< 0.5 in viewport coordinates where 0 is bottom, 1 is top)
            Assert.Less(viewportPos.y, 0.5f, "Viewmodel Y should be in the lower half of the screen");
            // Z must be in front of camera
            Assert.Greater(viewportPos.z, 0f, "Viewmodel must be in front of the camera near plane");
        }

        [Test]
        public void Viewmodel_AttachWeaponModel_CleansOldModelsAndStripsColliders()
        {
            GameObject mockWeaponPrefab = new GameObject("MockPistol");
            mockWeaponPrefab.AddComponent<BoxCollider>();

            GameObject attached = _viewmodel.AttachWeaponModel(mockWeaponPrefab);

            Assert.IsNotNull(attached);
            Assert.AreEqual(1, _viewmodel.WeaponHolder.childCount);
            // Verify colliders are stripped to prevent blocking gameplay hitscan raycasts
            Assert.IsNull(attached.GetComponent<BoxCollider>());

            Object.DestroyImmediate(mockWeaponPrefab);
        }
    }
}
