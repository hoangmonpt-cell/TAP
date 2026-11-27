using UnityEditor;
using UnityEngine;
using System.IO;
using VStrike.Characters;
using VStrike.Combat;

namespace VStrike.Editor
{
    /// <summary>
    /// Phase 02, 03, 05, 06, 08: Automated Builder for Modular Tactical FPS Placeholder Character.
    /// Constructs the complete 1.80m tall humanoid character strictly from Unity Primitives,
    /// sets up joint hierarchies, assigns shared materials, generates 17 distinct hitboxes,
    /// weapon sockets, and saves as reusable Prefabs.
    /// </summary>
    public static class TacticalCharacterBuilder
    {
        private const string PREFAB_DIR = "Assets/Characters/Placeholder/Prefabs";
        private const string MAT_DIR = "Assets/Characters/Placeholder/Materials";

        [MenuItem("TAP/Build Tactical Placeholder Character")]
        [MenuItem("V-Strike/Build Tactical Placeholder Character")]
        public static GameObject BuildTacticalCharacter()
        {
            if (!Directory.Exists(PREFAB_DIR)) Directory.CreateDirectory(PREFAB_DIR);

            // 1. Load Shared Materials
            Material matDarkArmor = AssetDatabase.LoadAssetAtPath<Material>($"{MAT_DIR}/MAT_Character_DarkArmor.mat");
            Material matUniform = AssetDatabase.LoadAssetAtPath<Material>($"{MAT_DIR}/MAT_Character_Uniform.mat");
            Material matLightArmor = AssetDatabase.LoadAssetAtPath<Material>($"{MAT_DIR}/MAT_Character_LightArmor.mat");
            Material matAccent = AssetDatabase.LoadAssetAtPath<Material>($"{MAT_DIR}/MAT_Character_Accent.mat");
            Material matSkin = AssetDatabase.LoadAssetAtPath<Material>($"{MAT_DIR}/MAT_Character_Skin.mat");
            Material matHair = AssetDatabase.LoadAssetAtPath<Material>($"{MAT_DIR}/MAT_Character_Hair.mat");
            Material matVisor = AssetDatabase.LoadAssetAtPath<Material>($"{MAT_DIR}/MAT_Character_Visor.mat");
            Material matVisorEmit = AssetDatabase.LoadAssetAtPath<Material>($"{MAT_DIR}/MAT_Character_VisorEmission.mat");

            // 2. Create Root Hierarchy
            GameObject playerRoot = new GameObject("Placeholder_Character");
            playerRoot.transform.position = Vector3.zero;
            playerRoot.transform.rotation = Quaternion.identity;
            playerRoot.transform.localScale = Vector3.one;

            GameObject visualRoot = new GameObject("Visual_Root");
            visualRoot.transform.SetParent(playerRoot.transform, false);

            GameObject placeholderModel = new GameObject("Placeholder_Model");
            placeholderModel.transform.SetParent(visualRoot.transform, false);

            GameObject rigRoot = new GameObject("Rig_Root");
            rigRoot.transform.SetParent(placeholderModel.transform, false);

            GameObject hitboxRoot = new GameObject("Hitbox_Root");
            hitboxRoot.transform.SetParent(playerRoot.transform, false);

            GameObject weaponRoot = new GameObject("Weapon_Root");
            weaponRoot.transform.SetParent(playerRoot.transform, false);

            // 3. Construct Joints (Empty GameObjects with Scale 1,1,1 at anatomical pivot positions)
            // Pelvis (Calibrated so bottom of boot sole rests exactly at Y = 0.000m, standing height = 1.800m)
            Transform pelvisJoint = CreateJoint("Pelvis_Joint", rigRoot.transform, new Vector3(0f, 0.940f, 0f));
            CreateMeshPart("Pelvis_Mesh", PrimitiveType.Cube, pelvisJoint, new Vector3(0f, 0f, 0f), new Vector3(0.34f, 0.18f, 0.23f), matUniform);

            // Spine & Abdomen
            Transform spineJoint = CreateJoint("Spine_Joint", pelvisJoint, new Vector3(0f, 0.125f, 0f));
            CreateMeshPart("Abdomen_Mesh", PrimitiveType.Cube, spineJoint, new Vector3(0f, 0f, 0f), new Vector3(0.32f, 0.18f, 0.20f), matUniform);

            // Chest & Torso Armor
            Transform chestJoint = CreateJoint("Chest_Joint", spineJoint, new Vector3(0f, 0.190f, 0f));
            CreateMeshPart("Chest_Mesh", PrimitiveType.Cube, chestJoint, new Vector3(0f, 0f, 0f), new Vector3(0.44f, 0.36f, 0.24f), matDarkArmor);

            // Chest Tactical Armor Plates & Cyan Core
            CreateMeshPart("Chest_Armor_Plate", PrimitiveType.Cube, chestJoint, new Vector3(0f, 0.02f, 0.13f), new Vector3(0.40f, 0.30f, 0.05f), matLightArmor);
            CreateMeshPart("Back_Armor_Plate", PrimitiveType.Cube, chestJoint, new Vector3(0f, 0.02f, -0.13f), new Vector3(0.40f, 0.30f, 0.05f), matDarkArmor);
            CreateMeshPart("Chest_Core_Accent", PrimitiveType.Cylinder, chestJoint, new Vector3(0f, 0.06f, 0.16f), new Vector3(0.08f, 0.01f, 0.08f), matAccent, Quaternion.Euler(90f, 0f, 0f));

            // Tactical Belt & Pouches (under Pelvis)
            CreateMeshPart("Tactical_Belt", PrimitiveType.Cube, pelvisJoint, new Vector3(0f, 0.07f, 0f), new Vector3(0.37f, 0.06f, 0.26f), matHair);
            CreateMeshPart("Belt_Buckle", PrimitiveType.Cube, pelvisJoint, new Vector3(0f, 0.07f, 0.14f), new Vector3(0.08f, 0.07f, 0.02f), matAccent);
            CreateMeshPart("Utility_Pouch_L", PrimitiveType.Cube, pelvisJoint, new Vector3(-0.20f, 0.05f, 0f), new Vector3(0.06f, 0.12f, 0.14f), matDarkArmor);
            CreateMeshPart("Utility_Pouch_R", PrimitiveType.Cube, pelvisJoint, new Vector3(0.20f, 0.05f, 0f), new Vector3(0.06f, 0.12f, 0.14f), matDarkArmor);

            // Neck
            Transform neckJoint = CreateJoint("Neck_Joint", chestJoint, new Vector3(0f, 0.230f, 0f));
            CreateMeshPart("Neck_Mesh", PrimitiveType.Cylinder, neckJoint, new Vector3(0f, 0f, 0f), new Vector3(0.12f, 0.04f, 0.12f), matSkin);

            // Head & Facial Details
            Transform headJoint = CreateJoint("Head_Joint", neckJoint, new Vector3(0f, 0.170f, 0f));
            CreateMeshPart("Head_Mesh", PrimitiveType.Sphere, headJoint, new Vector3(0f, 0f, 0f), new Vector3(0.23f, 0.27f, 0.23f), matSkin);

            // Hair
            CreateMeshPart("Hair_Top", PrimitiveType.Cube, headJoint, new Vector3(0f, 0.12f, -0.01f), new Vector3(0.24f, 0.06f, 0.24f), matHair);
            CreateMeshPart("Hair_Front", PrimitiveType.Cube, headJoint, new Vector3(0f, 0.08f, 0.11f), new Vector3(0.22f, 0.05f, 0.05f), matHair);
            CreateMeshPart("Hair_Back", PrimitiveType.Cube, headJoint, new Vector3(0f, 0.02f, -0.11f), new Vector3(0.23f, 0.14f, 0.04f), matHair);

            // Tactical Glasses / Visor with Cyan Glow
            CreateMeshPart("Tactical_Visor", PrimitiveType.Cube, headJoint, new Vector3(0f, 0.02f, 0.11f), new Vector3(0.20f, 0.06f, 0.05f), matVisor);
            CreateMeshPart("Visor_Emission_Strip", PrimitiveType.Cube, headJoint, new Vector3(0f, 0.02f, 0.138f), new Vector3(0.18f, 0.015f, 0.01f), matVisorEmit);

            // ── LEFT ARM ──
            Transform shL = CreateJoint("Shoulder_L_Joint", chestJoint, new Vector3(-0.25f, 0.14f, 0f));
            CreateMeshPart("Shoulder_L_Mesh", PrimitiveType.Sphere, shL, Vector3.zero, new Vector3(0.15f, 0.15f, 0.15f), matLightArmor);

            Transform uArmL = CreateJoint("UpperArm_L_Joint", shL, new Vector3(-0.06f, -0.08f, 0f));
            CreateMeshPart("UpperArm_L_Mesh", PrimitiveType.Capsule, uArmL, new Vector3(0f, -0.08f, 0f), new Vector3(0.13f, 0.14f, 0.13f), matUniform);

            Transform elbL = CreateJoint("Elbow_L_Joint", uArmL, new Vector3(0f, -0.22f, 0f));
            CreateMeshPart("Elbow_L_Pad", PrimitiveType.Sphere, elbL, Vector3.zero, new Vector3(0.12f, 0.12f, 0.12f), matDarkArmor);

            Transform fArmL = CreateJoint("Forearm_L_Joint", elbL, Vector3.zero);
            CreateMeshPart("Forearm_L_Mesh", PrimitiveType.Capsule, fArmL, new Vector3(0f, -0.11f, 0f), new Vector3(0.11f, 0.125f, 0.11f), matUniform);

            Transform hndL = CreateJoint("Hand_L_Joint", fArmL, new Vector3(0f, -0.24f, 0f));
            CreateMeshPart("Hand_L_Mesh", PrimitiveType.Cube, hndL, new Vector3(0f, -0.04f, 0f), new Vector3(0.10f, 0.14f, 0.09f), matHair); // Tactical Glove
            Transform leftHandSocket = CreateJoint("LeftHandSocket", hndL, new Vector3(0f, -0.05f, 0.02f));

            // ── RIGHT ARM ──
            Transform shR = CreateJoint("Shoulder_R_Joint", chestJoint, new Vector3(0.25f, 0.14f, 0f));
            CreateMeshPart("Shoulder_R_Mesh", PrimitiveType.Sphere, shR, Vector3.zero, new Vector3(0.15f, 0.15f, 0.15f), matLightArmor);

            Transform uArmR = CreateJoint("UpperArm_R_Joint", shR, new Vector3(0.06f, -0.08f, 0f));
            CreateMeshPart("UpperArm_R_Mesh", PrimitiveType.Capsule, uArmR, new Vector3(0f, -0.08f, 0f), new Vector3(0.13f, 0.14f, 0.13f), matUniform);

            Transform elbR = CreateJoint("Elbow_R_Joint", uArmR, new Vector3(0f, -0.22f, 0f));
            CreateMeshPart("Elbow_R_Pad", PrimitiveType.Sphere, elbR, Vector3.zero, new Vector3(0.12f, 0.12f, 0.12f), matDarkArmor);

            Transform fArmR = CreateJoint("Forearm_R_Joint", elbR, Vector3.zero);
            CreateMeshPart("Forearm_R_Mesh", PrimitiveType.Capsule, fArmR, new Vector3(0f, -0.11f, 0f), new Vector3(0.11f, 0.125f, 0.11f), matUniform);

            Transform hndR = CreateJoint("Hand_R_Joint", fArmR, new Vector3(0f, -0.24f, 0f));
            CreateMeshPart("Hand_R_Mesh", PrimitiveType.Cube, hndR, new Vector3(0f, -0.04f, 0f), new Vector3(0.10f, 0.14f, 0.09f), matHair); // Tactical Glove
            Transform rightHandSocket = CreateJoint("RightHandSocket", hndR, new Vector3(0f, -0.05f, 0.02f));

            // ── LEFT LEG ──
            Transform hipL = CreateJoint("Hip_L_Joint", pelvisJoint, new Vector3(-0.11f, -0.08f, 0f));
            Transform thighL = CreateJoint("Thigh_L_Joint", hipL, Vector3.zero);
            CreateMeshPart("Thigh_L_Mesh", PrimitiveType.Capsule, thighL, new Vector3(0f, -0.16f, 0f), new Vector3(0.17f, 0.195f, 0.17f), matUniform);

            Transform kneeL = CreateJoint("Knee_L_Joint", thighL, new Vector3(0f, -0.37f, 0f));
            CreateMeshPart("Knee_L_Armor", PrimitiveType.Sphere, kneeL, new Vector3(0f, 0f, 0.04f), new Vector3(0.14f, 0.14f, 0.14f), matDarkArmor);

            Transform legL = CreateJoint("LowerLeg_L_Joint", kneeL, Vector3.zero);
            CreateMeshPart("LowerLeg_L_Mesh", PrimitiveType.Capsule, legL, new Vector3(0f, -0.18f, 0f), new Vector3(0.13f, 0.18f, 0.13f), matUniform);

            Transform ftL = CreateJoint("Foot_L_Joint", legL, new Vector3(0f, -0.39f, 0f));
            CreateMeshPart("Foot_L_Mesh", PrimitiveType.Cube, ftL, new Vector3(0f, -0.04f, 0.05f), new Vector3(0.14f, 0.10f, 0.26f), matDarkArmor); // Tactical Boot
            CreateMeshPart("Boot_L_Sole", PrimitiveType.Cube, ftL, new Vector3(0f, -0.09f, 0.05f), new Vector3(0.15f, 0.02f, 0.27f), matHair);

            // ── RIGHT LEG ──
            Transform hipR = CreateJoint("Hip_R_Joint", pelvisJoint, new Vector3(0.11f, -0.08f, 0f));
            Transform thighR = CreateJoint("Thigh_R_Joint", hipR, Vector3.zero);
            CreateMeshPart("Thigh_R_Mesh", PrimitiveType.Capsule, thighR, new Vector3(0f, -0.16f, 0f), new Vector3(0.17f, 0.195f, 0.17f), matUniform);

            Transform kneeR = CreateJoint("Knee_R_Joint", thighR, new Vector3(0f, -0.37f, 0f));
            CreateMeshPart("Knee_R_Armor", PrimitiveType.Sphere, kneeR, new Vector3(0f, 0f, 0.04f), new Vector3(0.14f, 0.14f, 0.14f), matDarkArmor);

            Transform legR = CreateJoint("LowerLeg_R_Joint", kneeR, Vector3.zero);
            CreateMeshPart("LowerLeg_R_Mesh", PrimitiveType.Capsule, legR, new Vector3(0f, -0.18f, 0f), new Vector3(0.13f, 0.18f, 0.13f), matUniform);

            Transform ftR = CreateJoint("Foot_R_Joint", legR, new Vector3(0f, -0.39f, 0f));
            CreateMeshPart("Foot_R_Mesh", PrimitiveType.Cube, ftR, new Vector3(0f, -0.04f, 0.05f), new Vector3(0.14f, 0.10f, 0.26f), matDarkArmor);
            CreateMeshPart("Boot_R_Sole", PrimitiveType.Cube, ftR, new Vector3(0f, -0.09f, 0.05f), new Vector3(0.15f, 0.02f, 0.27f), matHair);

            // 4. Auxiliary Weapon Sockets
            Transform leftHandIKTarget = CreateJoint("LeftHandIKTarget", weaponRoot.transform, new Vector3(-0.15f, 1.25f, 0.45f));
            Transform muzzlePoint = CreateJoint("MuzzlePoint", weaponRoot.transform, new Vector3(0.15f, 1.30f, 0.95f));
            Transform aimPoint = CreateJoint("AimPoint", weaponRoot.transform, new Vector3(0f, 1.55f, 0.45f));
            Transform magSocket = CreateJoint("MagazineSocket", weaponRoot.transform, new Vector3(0.15f, 1.15f, 0.40f));
            Transform ejectPoint = CreateJoint("ShellEjectPoint", weaponRoot.transform, new Vector3(0.18f, 1.32f, 0.38f));

            Transform backWeaponSocket = CreateJoint("BackWeaponSocket", chestJoint, new Vector3(0f, 0.05f, -0.18f), Quaternion.Euler(0f, 0f, 45f));
            Transform hipWeaponSocket = CreateJoint("HipWeaponSocket", pelvisJoint, new Vector3(0.22f, 0.02f, 0f), Quaternion.Euler(90f, 0f, 0f));
            Transform knifeSocket = CreateJoint("KnifeSocket", pelvisJoint, new Vector3(-0.16f, 0.05f, 0.12f));

            // 5. Attach TacticalWeaponSockets component
            TacticalWeaponSockets socketsComp = playerRoot.AddComponent<TacticalWeaponSockets>();
            socketsComp.InitializeSockets(
                rightHandSocket, leftHandSocket, leftHandIKTarget,
                muzzlePoint, aimPoint, magSocket, ejectPoint,
                backWeaponSocket, hipWeaponSocket, knifeSocket);

            // 6. Build the 17 Precise Hitboxes under Hitbox_Root
            ModularHitboxSystem hitboxSystem = playerRoot.AddComponent<ModularHitboxSystem>();

            // Head & Neck
            CreateHitboxEntry(hitboxRoot.transform, hitboxSystem, BodyRegion.Head, HitboxType.Head, headJoint, PrimitiveType.Sphere, new Vector3(0.28f, 0.28f, 0.28f));
            CreateHitboxEntry(hitboxRoot.transform, hitboxSystem, BodyRegion.Neck, HitboxType.Body, neckJoint, PrimitiveType.Capsule, new Vector3(0.16f, 0.16f, 0.16f));

            // Torso (Chest, Abdomen, Pelvis)
            CreateHitboxEntry(hitboxRoot.transform, hitboxSystem, BodyRegion.Chest, HitboxType.Body, chestJoint, PrimitiveType.Cube, new Vector3(0.48f, 0.40f, 0.28f));
            CreateHitboxEntry(hitboxRoot.transform, hitboxSystem, BodyRegion.Abdomen, HitboxType.Body, spineJoint, PrimitiveType.Cube, new Vector3(0.36f, 0.22f, 0.24f));
            CreateHitboxEntry(hitboxRoot.transform, hitboxSystem, BodyRegion.Pelvis, HitboxType.Body, pelvisJoint, PrimitiveType.Cube, new Vector3(0.38f, 0.22f, 0.26f));

            // Left Arm & Hand
            CreateHitboxEntry(hitboxRoot.transform, hitboxSystem, BodyRegion.UpperArm_L, HitboxType.Body, uArmL, PrimitiveType.Capsule, new Vector3(0.16f, 0.32f, 0.16f), new Vector3(0f, -0.08f, 0f));
            CreateHitboxEntry(hitboxRoot.transform, hitboxSystem, BodyRegion.Forearm_L, HitboxType.Body, fArmL, PrimitiveType.Capsule, new Vector3(0.14f, 0.28f, 0.14f), new Vector3(0f, -0.11f, 0f));
            CreateHitboxEntry(hitboxRoot.transform, hitboxSystem, BodyRegion.Hand_L, HitboxType.Body, hndL, PrimitiveType.Cube, new Vector3(0.13f, 0.16f, 0.11f), new Vector3(0f, -0.04f, 0f));

            // Right Arm & Hand
            CreateHitboxEntry(hitboxRoot.transform, hitboxSystem, BodyRegion.UpperArm_R, HitboxType.Body, uArmR, PrimitiveType.Capsule, new Vector3(0.16f, 0.32f, 0.16f), new Vector3(0f, -0.08f, 0f));
            CreateHitboxEntry(hitboxRoot.transform, hitboxSystem, BodyRegion.Forearm_R, HitboxType.Body, fArmR, PrimitiveType.Capsule, new Vector3(0.14f, 0.28f, 0.14f), new Vector3(0f, -0.11f, 0f));
            CreateHitboxEntry(hitboxRoot.transform, hitboxSystem, BodyRegion.Hand_R, HitboxType.Body, hndR, PrimitiveType.Cube, new Vector3(0.13f, 0.16f, 0.11f), new Vector3(0f, -0.04f, 0f));

            // Left Leg & Foot
            CreateHitboxEntry(hitboxRoot.transform, hitboxSystem, BodyRegion.Thigh_L, HitboxType.Legs, thighL, PrimitiveType.Capsule, new Vector3(0.20f, 0.42f, 0.20f), new Vector3(0f, -0.16f, 0f));
            CreateHitboxEntry(hitboxRoot.transform, hitboxSystem, BodyRegion.LowerLeg_L, HitboxType.Legs, legL, PrimitiveType.Capsule, new Vector3(0.16f, 0.40f, 0.16f), new Vector3(0f, -0.18f, 0f));
            CreateHitboxEntry(hitboxRoot.transform, hitboxSystem, BodyRegion.Foot_L, HitboxType.Legs, ftL, PrimitiveType.Cube, new Vector3(0.16f, 0.12f, 0.28f), new Vector3(0f, -0.04f, 0.05f));

            // Right Leg & Foot
            CreateHitboxEntry(hitboxRoot.transform, hitboxSystem, BodyRegion.Thigh_R, HitboxType.Legs, thighR, PrimitiveType.Capsule, new Vector3(0.20f, 0.42f, 0.20f), new Vector3(0f, -0.16f, 0f));
            CreateHitboxEntry(hitboxRoot.transform, hitboxSystem, BodyRegion.LowerLeg_R, HitboxType.Legs, legR, PrimitiveType.Capsule, new Vector3(0.16f, 0.40f, 0.16f), new Vector3(0f, -0.18f, 0f));
            CreateHitboxEntry(hitboxRoot.transform, hitboxSystem, BodyRegion.Foot_R, HitboxType.Legs, ftR, PrimitiveType.Cube, new Vector3(0.16f, 0.12f, 0.28f), new Vector3(0f, -0.04f, 0.05f));

            // 7. Attach CharacterModelBinding
            CharacterModelBinding binding = playerRoot.AddComponent<CharacterModelBinding>();
            binding.InitializeBinding(
                placeholderModel, visualRoot.transform, rigRoot.transform, hitboxRoot.transform, weaponRoot.transform,
                pelvisJoint, spineJoint, chestJoint, neckJoint, headJoint,
                shL, uArmL, elbL, hndL,
                shR, uArmR, elbR, hndR,
                hipL, kneeL, ftL,
                hipR, kneeR, ftR,
                rightHandSocket, leftHandSocket, leftHandIKTarget,
                muzzlePoint, aimPoint, magSocket, ejectPoint,
                backWeaponSocket, hipWeaponSocket, knifeSocket);

            // 8. Attach CharacterPoseController (Defaults to RifleReady)
            CharacterPoseController poseController = playerRoot.AddComponent<CharacterPoseController>();
            poseController.ApplyPose(TacticalPose.RifleReady);

            // Save Prefab
            string prefabPath = $"{PREFAB_DIR}/Placeholder_Character.prefab";
            PrefabUtility.SaveAsPrefabAsset(playerRoot, prefabPath);
            Debug.Log($"<color=green>[TacticalCharacterBuilder]</color> Successfully created {prefabPath}!");

            return playerRoot;
        }

        private static Transform CreateJoint(string name, Transform parent, Vector3 localPos, Quaternion localRot = default)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = (localRot == default) ? Quaternion.identity : localRot;
            go.transform.localScale = Vector3.one; // Critical rule: Joint scale must always be (1,1,1)
            return go.transform;
        }

        private static GameObject CreateMeshPart(string name, PrimitiveType type, Transform parent, Vector3 localPos, Vector3 localScale, Material mat, Quaternion localRot = default)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = (localRot == default) ? Quaternion.identity : localRot;
            go.transform.localScale = localScale;

            // Remove visual collider so it never collides with character controller or bullet hitboxes
            Collider col = go.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);

            MeshRenderer mr = go.GetComponent<MeshRenderer>();
            if (mr != null && mat != null)
            {
                mr.sharedMaterial = mat;
            }

            return go;
        }

        private static void CreateHitboxEntry(Transform root, ModularHitboxSystem system, BodyRegion region, HitboxType zone, Transform joint, PrimitiveType shape, Vector3 size, Vector3 offset = default)
        {
            GameObject hbGo = new GameObject($"{region}_Hitbox");
            hbGo.transform.SetParent(root, false);
            hbGo.transform.position = joint.position + joint.TransformDirection(offset);
            hbGo.transform.rotation = joint.rotation;

            Collider col;
            if (shape == PrimitiveType.Sphere)
            {
                SphereCollider sc = hbGo.AddComponent<SphereCollider>();
                sc.radius = size.x * 0.5f;
                sc.isTrigger = true;
                col = sc;
            }
            else if (shape == PrimitiveType.Capsule)
            {
                CapsuleCollider cc = hbGo.AddComponent<CapsuleCollider>();
                cc.radius = size.x * 0.5f;
                cc.height = size.y;
                cc.direction = 1; // Y-axis
                cc.isTrigger = true;
                col = cc;
            }
            else
            {
                BoxCollider bc = hbGo.AddComponent<BoxCollider>();
                bc.size = size;
                bc.isTrigger = true;
                col = bc;
            }

            system.RegisterHitbox(region, zone, joint, col, offset);
        }
    }
}
