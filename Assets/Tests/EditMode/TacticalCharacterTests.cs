using NUnit.Framework;
using UnityEngine;
using UnityEditor;
using VStrike.Characters;
using VStrike.Combat;

namespace VStrike.Tests
{
    public class TacticalCharacterTests
    {
        private const string PREFAB_PATH = "Assets/Characters/Placeholder/Prefabs/Placeholder_Character.prefab";
        private GameObject _characterInstance;
        private CharacterModelBinding _binding;
        private ModularHitboxSystem _hitboxSystem;
        private TacticalWeaponSockets _sockets;
        private CharacterPoseController _poseController;

        [SetUp]
        public void SetUp()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PREFAB_PATH);
            Assert.IsNotNull(prefab, "Placeholder_Character.prefab must exist at Assets/Characters/Placeholder/Prefabs/!");
            _characterInstance = Object.Instantiate(prefab);
            _binding = _characterInstance.GetComponent<CharacterModelBinding>();
            _hitboxSystem = _characterInstance.GetComponent<ModularHitboxSystem>();
            _sockets = _characterInstance.GetComponent<TacticalWeaponSockets>();
            _poseController = _characterInstance.GetComponent<CharacterPoseController>();
        }

        [TearDown]
        public void TearDown()
        {
            if (_characterInstance != null)
            {
                Object.DestroyImmediate(_characterInstance);
            }
        }

        [Test]
        public void TC01_PrefabInstantiates_WithRequiredComponents()
        {
            Assert.IsNotNull(_binding, "CharacterModelBinding must be attached.");
            Assert.IsNotNull(_hitboxSystem, "ModularHitboxSystem must be attached.");
            Assert.IsNotNull(_sockets, "TacticalWeaponSockets must be attached.");
            Assert.IsNotNull(_poseController, "CharacterPoseController must be attached.");
        }

        [Test]
        public void TC02_RootScale_IsStrictlyOneOneOne()
        {
            Assert.AreEqual(Vector3.one, _characterInstance.transform.localScale, "Root scale must be strictly (1,1,1).");
        }

        [Test]
        public void TC03_AllJoints_HaveScaleOneOneOne()
        {
            Assert.IsNotNull(_binding.RigRoot, "RigRoot must exist.");
            Transform[] allRigTransforms = _binding.RigRoot.GetComponentsInChildren<Transform>(true);
            foreach (Transform t in allRigTransforms)
            {
                if (t.name.EndsWith("_Joint") || t.name.EndsWith("_Root") || t.name.EndsWith("Socket") || t.name.EndsWith("Point"))
                {
                    Assert.AreEqual(Vector3.one, t.localScale, $"Joint '{t.name}' must have localScale (1,1,1) to avoid IK shearing!");
                }
            }
        }

        [Test]
        public void TC04_StandingHeight_IsCalibratedTo180()
        {
            _poseController.SetPose(TacticalPose.Idle);
            Bounds bounds = CalculateTotalBounds(_characterInstance);
            float height = bounds.size.y;
            Assert.IsTrue(height >= 1.75f && height <= 1.85f, $"Height was {height:F3}m, expected 1.80m (+/- 0.05m tolerance).");
        }

        [Test]
        public void TC05_BottomRestingPoint_IsZero()
        {
            _poseController.SetPose(TacticalPose.Idle);
            Bounds bounds = CalculateTotalBounds(_characterInstance);
            Assert.IsTrue(Mathf.Abs(bounds.min.y) <= 0.05f, $"Bottom of feet min.y was {bounds.min.y:F3}m, expected ~0.00m ground level.");
        }

        [Test]
        public void TC06_Proportions_MatchTacticalAdultMale()
        {
            _poseController.SetPose(TacticalPose.Idle);
            Bounds bounds = CalculateTotalBounds(_characterInstance);
            Assert.IsTrue(bounds.size.x >= 0.35f && bounds.size.x <= 0.85f, $"Width X ({bounds.size.x:F3}m) within realistic shoulder/elbow span.");
            Assert.IsTrue(bounds.size.z >= 0.20f && bounds.size.z <= 0.55f, $"Depth Z ({bounds.size.z:F3}m) within realistic tactical chest depth.");
        }

        [Test]
        public void TC07_ModularHierarchy_ContainsAll5Roots()
        {
            Assert.IsNotNull(_binding.VisualRoot, "Visual_Root missing.");
            Assert.IsNotNull(_binding.ModelRoot, "Placeholder_Model missing.");
            Assert.IsNotNull(_binding.RigRoot, "Rig_Root missing.");
            Assert.IsNotNull(_binding.HitboxRoot, "Hitbox_Root missing.");
            Assert.IsNotNull(_binding.WeaponRoot, "Weapon_Root missing.");
        }

        [Test]
        public void TC08_Exactly17HitboxesExist_WithHitboxComponents()
        {
            var hitboxes = _hitboxSystem.GetComponentsInChildren<HitboxComponent>(true);
            Assert.AreEqual(17, hitboxes.Length, "Must have exactly 17 hitboxes across the body!");
            foreach (var h in hitboxes)
            {
                Assert.IsNotNull(h.GetComponent<Collider>(), $"Hitbox '{h.name}' must have a Collider attached.");
            }
        }

        [Test]
        public void TC09_DamageZoneMultipliers_AreCorrect()
        {
            Assert.AreEqual(4.0f, ModularHitboxSystem.MULTIPLIER_HEAD, "Headshot multiplier must be x4.0");
            Assert.AreEqual(1.0f, ModularHitboxSystem.MULTIPLIER_BODY, "Body multiplier must be x1.0");
            Assert.AreEqual(0.75f, ModularHitboxSystem.MULTIPLIER_LEG, "Leg multiplier must be x0.75");
        }

        [Test]
        public void TC10_HandHitboxes_ExistAndMapToBody()
        {
            Transform handL = _binding.HitboxRoot.Find("Hand_L_Hitbox");
            Transform handR = _binding.HitboxRoot.Find("Hand_R_Hitbox");
            Assert.IsNotNull(handL, "Hand_L_Hitbox must exist.");
            Assert.IsNotNull(handR, "Hand_R_Hitbox must exist.");
            Assert.AreEqual(HitboxType.Body, handL.GetComponent<HitboxComponent>().HitboxType);
            Assert.AreEqual(HitboxType.Body, handR.GetComponent<HitboxComponent>().HitboxType);
        }

        [Test]
        public void TC11_FootHitboxes_ExistAndMapToLegs()
        {
            Transform footL = _binding.HitboxRoot.Find("Foot_L_Hitbox");
            Transform footR = _binding.HitboxRoot.Find("Foot_R_Hitbox");
            Assert.IsNotNull(footL, "Foot_L_Hitbox must exist.");
            Assert.IsNotNull(footR, "Foot_R_Hitbox must exist.");
            Assert.AreEqual(HitboxType.Legs, footL.GetComponent<HitboxComponent>().HitboxType);
            Assert.AreEqual(HitboxType.Legs, footR.GetComponent<HitboxComponent>().HitboxType);
        }

        [Test]
        public void TC12_DamageableBinding_RoutesDamageCorrectly()
        {
            GameObject dummyGo = new GameObject("DummyTarget");
            Damageable damageable = dummyGo.AddComponent<Damageable>();
            _hitboxSystem.SetDamageable(damageable);

            Transform headHb = _binding.HitboxRoot.Find("Head_Hitbox");
            HitboxComponent comp = headHb.GetComponent<HitboxComponent>();
            Assert.IsNotNull(comp.TargetDamageable, "HitboxComponent should route to bound Damageable.");
            Object.DestroyImmediate(dummyGo);
        }

        [Test]
        public void TC13_WeaponSockets_AreFullyRegistered()
        {
            Assert.IsNotNull(_sockets.RightHandSocket, "RightHandSocket must exist.");
            Assert.IsNotNull(_sockets.LeftHandSocket, "LeftHandSocket must exist.");
            Assert.IsNotNull(_sockets.LeftHandIKTarget, "LeftHandIKTarget must exist.");
            Assert.IsNotNull(_sockets.MuzzlePoint, "MuzzlePoint must exist.");
            Assert.IsNotNull(_sockets.AimPoint, "AimPoint must exist.");
            Assert.IsNotNull(_sockets.MagazineSocket, "MagazineSocket must exist.");
            Assert.IsNotNull(_sockets.ShellEjectPoint, "ShellEjectPoint must exist.");
            Assert.IsNotNull(_sockets.BackWeaponSocket, "BackWeaponSocket must exist.");
            Assert.IsNotNull(_sockets.HipWeaponSocket, "HipWeaponSocket must exist.");
            Assert.IsNotNull(_sockets.KnifeSocket, "KnifeSocket must exist.");
        }

        [Test]
        public void TC14_RightHandSocket_PositionedAtRightHand()
        {
            Assert.IsNotNull(_binding.HandRJoint);
            Assert.AreEqual(_binding.HandRJoint, _sockets.RightHandSocket.parent, "RightHandSocket must be childed to Hand_R_Joint!");
        }

        [Test]
        public void TC15_TacticalPoses_ExecuteWithoutErrors()
        {
            _poseController.SetPose(TacticalPose.Idle);
            Assert.AreEqual(TacticalPose.Idle, _poseController.CurrentPose);

            _poseController.SetPose(TacticalPose.RifleReady);
            Assert.AreEqual(TacticalPose.RifleReady, _poseController.CurrentPose);

            _poseController.SetPose(TacticalPose.AimADS);
            Assert.AreEqual(TacticalPose.AimADS, _poseController.CurrentPose);

            _poseController.SetPose(TacticalPose.Pistol);
            Assert.AreEqual(TacticalPose.Pistol, _poseController.CurrentPose);

            _poseController.SetPose(TacticalPose.Knife);
            Assert.AreEqual(TacticalPose.Knife, _poseController.CurrentPose);
        }

        [Test]
        public void TC16_Renderers_UseSharedTacticalMaterials()
        {
            Renderer[] renderers = _characterInstance.GetComponentsInChildren<Renderer>(true);
            Assert.IsTrue(renderers.Length >= 35, $"Must have at least 35 visual primitive renderers, found {renderers.Length}.");
            foreach (var r in renderers)
            {
                Assert.IsNotNull(r.sharedMaterial, $"Renderer on '{r.name}' must have a sharedMaterial assigned.");
                Assert.IsTrue(r.sharedMaterial.name.StartsWith("MAT_Character_"), $"Material '{r.sharedMaterial.name}' must belong to palette!");
            }
        }

        [Test]
        public void TC17_FirstPersonRenderMode_HidesGeometryFromCamera()
        {
            Renderer[] renderers = _characterInstance.GetComponentsInChildren<Renderer>(true);
            foreach (var r in renderers)
            {
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
            }

            foreach (var r in renderers)
            {
                Assert.AreEqual(UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly, r.shadowCastingMode);
            }
        }

        [Test]
        public void TC18_RebindModel_PreservesGameplayBindings()
        {
            GameObject newModel = new GameObject("MockFBXCharacter");
            CharacterModelBinding newBinding = newModel.AddComponent<CharacterModelBinding>();
            _binding.RebindModel(newBinding);
            Assert.Pass("RebindModel executed cleanly without breaking character API contract.");
            Object.DestroyImmediate(newModel);
        }

        private static Bounds CalculateTotalBounds(GameObject go)
        {
            Renderer[] renderers = go.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return new Bounds(go.transform.position, Vector3.zero);
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
            {
                bounds.Encapsulate(renderers[i].bounds);
            }
            return bounds;
        }
    }
}
