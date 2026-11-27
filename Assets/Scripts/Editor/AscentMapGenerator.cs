#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using VStrike.Player;
using VStrike.Weapons;
using VStrike.Combat;
using VStrike.Abilities;
using VStrike.Round;
using VStrike.AI;
using VStrike.UI;
using VStrike.Economy;
using Unity.AI.Navigation;
using Unity.Cinemachine;

namespace VStrike.Editor
{
    [InitializeOnLoad]
    public static class AscentMapGenerator
    {
        private const string PRIMARY_SCENE_PATH = "Assets/Scenes/main.unity";
        private const string ASCENT_SCENE_PATH = "Assets/Scenes/AscentTacticalMap.unity";
        private const string MAT_DIR = "Assets/Materials/Ascent";
        private const float WALL_HEIGHT = 4.5f;
        private const float WALL_THICKNESS = 1.2f;

        private static Material s_floorMat;
        private static Material s_wallMat;
        private static Material s_siteAMat;
        private static Material s_siteBMat;
        private static Material s_coverMat;

        static AscentMapGenerator()
        {
            EditorApplication.delayCall += AutoSetupDefaultScene;
        }

        private static void AutoSetupDefaultScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;

            // If the active scene has no map or is missing the BuyMenuController, build everything in 1 go!
            if (Object.FindAnyObjectByType<RoundManager>() == null || Object.FindAnyObjectByType<BuyMenuController>() == null)
            {
                Debug.Log("<color=cyan>[V-Strike]</color> Setting up full game environment & Buy Menu into main.unity...");
                GenerateAscentMap();
            }
        }

        [MenuItem("TAP/Generate Ascent Tactical Map (Full Setup)")]
        [MenuItem("TAP/Re-generate Full Map & Buy Menu Now")]
        [MenuItem("V-Strike/Generate Ascent Tactical Map (Full Setup)")]
        [MenuItem("V-Strike/Re-generate Full Map & Buy Menu Now")]
        public static void GenerateAscentMap()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            EnsureMaterialsExist();

            GameObject mapRoot = new GameObject("Ascent_Map_Root");

            // 1. Directional Sun Light
            GameObject sunGo = new GameObject("Sun_DirectionalLight");
            sunGo.transform.parent = mapRoot.transform;
            Light sunLight = sunGo.AddComponent<Light>();
            sunLight.type = LightType.Directional;
            sunLight.color = new Color(1f, 0.98f, 0.92f);
            sunLight.intensity = 1.35f;
            sunLight.shadows = LightShadows.Soft;
            sunGo.transform.rotation = Quaternion.Euler(50f, -35f, 0f);

            // 2. Base Ground
            CreateFloor(mapRoot.transform, "Main_Ground_Bed", new Vector3(0f, -0.1f, 0f), new Vector3(100f, 0.2f, 115f), s_floorMat);

            // 3. Build Outer Boundary Walls (100x115m)
            BuildOuterPerimeter(mapRoot.transform);

            // 4. Build Attacker & Defender Spawns
            BuildSpawns(mapRoot.transform);

            // 5. Build Lane 1: A Side
            BuildASide(mapRoot.transform);

            // 6. Build Lane 2: Mid
            BuildMid(mapRoot.transform);

            // 7. Build Lane 3: B Side
            BuildBSide(mapRoot.transform);

            // 8. Place Spike Plant Zones (A & B)
            GameObject siteAZone = new GameObject("Zone_Site_A");
            siteAZone.transform.parent = mapRoot.transform;
            siteAZone.transform.position = new Vector3(25f, 0f, 20f);
            PlantZone pzA = siteAZone.AddComponent<PlantZone>();
            BoxCollider bcolA = siteAZone.AddComponent<BoxCollider>();
            bcolA.isTrigger = true;
            bcolA.size = new Vector3(16f, 4f, 16f);

            GameObject siteBZone = new GameObject("Zone_Site_B");
            siteBZone.transform.parent = mapRoot.transform;
            siteBZone.transform.position = new Vector3(-25f, 0f, 20f);
            PlantZone pzB = siteBZone.AddComponent<PlantZone>();
            BoxCollider bcolB = siteBZone.AddComponent<BoxCollider>();
            bcolB.isTrigger = true;
            bcolB.size = new Vector3(16f, 4f, 16f);

            // 9. Spike Device at Site B
            GameObject spikeGo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            spikeGo.name = "Spike_Device";
            spikeGo.transform.parent = mapRoot.transform;
            spikeGo.transform.localScale = new Vector3(0.6f, 0.35f, 0.6f);
            spikeGo.transform.position = new Vector3(-25f, 0.35f, 20f);
            if (s_coverMat != null) spikeGo.GetComponent<Renderer>().sharedMaterial = s_coverMat;
            SpikeController spike = spikeGo.AddComponent<SpikeController>();

            // 10. Round Manager & Economy
            GameObject roundMgrGo = new GameObject("RoundManager");
            roundMgrGo.transform.parent = mapRoot.transform;
            RoundManager roundManager = roundMgrGo.AddComponent<RoundManager>();
            EconomyManager economy = roundMgrGo.AddComponent<EconomyManager>();
            economy.Initialize(EconomyManager.STARTING_CREDITS, Team.Attackers);

            // 11. Player Setup & Full Tactical HUD
            GameObject player = CreatePlayerRigWithFullHUD(roundManager, spike, economy);
            player.transform.position = new Vector3(0f, 1f, -42f);
            player.transform.rotation = Quaternion.identity;

            // 12. 3 Defender AI Bots holding Chokepoints (Facing South towards Attackers)
            CreateAIBot("Bot_A_Site_Anchor", new Vector3(25f, 1f, 24f), Quaternion.Euler(0f, 180f, 0f), Team.Defenders, BotRole.Sentinel);
            CreateAIBot("Bot_Mid_Sniper", new Vector3(0f, 1f, 28f), Quaternion.Euler(0f, 180f, 0f), Team.Defenders, BotRole.Duelist);
            CreateAIBot("Bot_B_Site_Defender", new Vector3(-25f, 1f, 25f), Quaternion.Euler(0f, 180f, 0f), Team.Defenders, BotRole.Controller);

            // 13. Auto-bake NavMesh for AI Navigation
            NavMeshSurface navSurface = mapRoot.AddComponent<NavMeshSurface>();
            navSurface.collectObjects = CollectObjects.All;
            navSurface.BuildNavMesh();

            // Save Scene into primary main.unity and AscentTacticalMap.unity
            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            {
                AssetDatabase.CreateFolder("Assets", "Scenes");
            }

            EditorSceneManager.SaveScene(scene, PRIMARY_SCENE_PATH);
            EditorSceneManager.SaveScene(scene, ASCENT_SCENE_PATH);

            // Configure EditorBuildSettings so main.unity is default scene 0
            EditorBuildSettings.scenes = new EditorBuildSettingsScene[]
            {
                new EditorBuildSettingsScene(PRIMARY_SCENE_PATH, true),
                new EditorBuildSettingsScene(ASCENT_SCENE_PATH, true)
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"<color=green>[V-Strike]</color> Successfully built full Ascent Tactical Map with Complete HUD at: {PRIMARY_SCENE_PATH}");
        }

        private static void EnsureMaterialsExist()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Materials"))
            {
                AssetDatabase.CreateFolder("Assets", "Materials");
            }
            if (!AssetDatabase.IsValidFolder(MAT_DIR))
            {
                AssetDatabase.CreateFolder("Assets/Materials", "Ascent");
            }

            s_floorMat = GetOrCreatePersistentMaterial("Mat_Ascent_Floor.mat", new Color(0.38f, 0.40f, 0.44f));
            s_wallMat = GetOrCreatePersistentMaterial("Mat_Ascent_Wall.mat", new Color(0.24f, 0.26f, 0.30f));
            s_siteAMat = GetOrCreatePersistentMaterial("Mat_Site_A.mat", new Color(0.85f, 0.35f, 0.32f));
            s_siteBMat = GetOrCreatePersistentMaterial("Mat_Site_B.mat", new Color(0.28f, 0.58f, 0.88f));
            s_coverMat = GetOrCreatePersistentMaterial("Mat_Cover_Crate.mat", new Color(0.72f, 0.58f, 0.42f));

            // Ensure PolyOne weapon material shader is supported in active pipeline
            Material gunMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/PolyOne/Free Gun/Materials/Props_FreeGun_M.mat");
            if (gunMat != null)
            {
                Shader shader = FindBestShader();
                if (gunMat.shader == null || !gunMat.shader.isSupported || gunMat.shader.name == "Hidden/InternalErrorShader" ||
                    (UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline == null && gunMat.shader.name.Contains("Universal")))
                {
                    gunMat.shader = shader;
                    EditorUtility.SetDirty(gunMat);
                }
            }
        }

        private static Material GetOrCreatePersistentMaterial(string fileName, Color color)
        {
            string path = $"{MAT_DIR}/{fileName}";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);

            Shader shader = FindBestShader();

            if (mat == null)
            {
                mat = new Material(shader) { name = Path.GetFileNameWithoutExtension(fileName) };
                SetMaterialColor(mat, color);
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                if (mat.shader == null || mat.shader.name == "Hidden/InternalErrorShader" || !mat.shader.isSupported)
                {
                    mat.shader = shader;
                }
                SetMaterialColor(mat, color);
                EditorUtility.SetDirty(mat);
            }

            return mat;
        }

        private static Shader FindBestShader()
        {
            Shader shader = null;
            if (UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline != null)
            {
                shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Universal Render Pipeline/Simple Lit");
            }

            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Mobile/Diffuse");
            if (shader == null) shader = Shader.Find("Unlit/Color");
            if (shader == null) shader = Shader.Find("Diffuse");

            return shader;
        }

        private static void SetMaterialColor(Material mat, Color color)
        {
            if (mat == null) return;
            mat.color = color;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        }

        private static void BuildOuterPerimeter(Transform root)
        {
            CreateWall(root, "Bound_North", new Vector3(0f, WALL_HEIGHT * 0.5f, 55f), new Vector3(90f, WALL_HEIGHT, WALL_THICKNESS));
            CreateWall(root, "Bound_South", new Vector3(0f, WALL_HEIGHT * 0.5f, -55f), new Vector3(90f, WALL_HEIGHT, WALL_THICKNESS));
            CreateWall(root, "Bound_East", new Vector3(45f, WALL_HEIGHT * 0.5f, 0f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 110f));
            CreateWall(root, "Bound_West", new Vector3(-45f, WALL_HEIGHT * 0.5f, 0f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 110f));
        }

        private static void BuildSpawns(Transform root)
        {
            CreateWall(root, "AtkSpawn_Wall_L", new Vector3(-18f, WALL_HEIGHT * 0.5f, -44f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 20f));
            CreateWall(root, "AtkSpawn_Wall_R", new Vector3(18f, WALL_HEIGHT * 0.5f, -44f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 20f));

            CreateWall(root, "DefSpawn_Wall_Back", new Vector3(0f, WALL_HEIGHT * 0.5f, 42f), new Vector3(32f, WALL_HEIGHT, 2f));
            CreateCoverBox(root, "DefSpawn_Center_Block", new Vector3(0f, 1.5f, 48f), new Vector3(6f, 3f, 4f));
        }

        private static void BuildASide(Transform root)
        {
            GameObject aGroup = new GameObject("A_Side_Lane");
            aGroup.transform.parent = root;

            CreateWall(aGroup.transform, "A_Main_Outer_Wall", new Vector3(38f, WALL_HEIGHT * 0.5f, -10f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 42f));
            CreateWall(aGroup.transform, "A_Main_Inner_Wall", new Vector3(22f, WALL_HEIGHT * 0.5f, -10f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 32f));

            CreateFloor(aGroup.transform, "A_Site_Floor", new Vector3(26f, 0.01f, 20f), new Vector3(18f, 0.1f, 20f), s_siteAMat);

            CreateCoverBox(aGroup.transform, "A_Generator", new Vector3(20f, 1.8f, 24f), new Vector3(4.5f, 3.6f, 3f));
            CreateCoverBox(aGroup.transform, "A_Radianite_Box_1", new Vector3(28f, 1.25f, 16f), new Vector3(2.5f, 2.5f, 2.5f));
            CreateCoverBox(aGroup.transform, "A_Radianite_Box_2", new Vector3(28f, 2.75f, 16f), new Vector3(2.2f, 1.5f, 2.2f));

            CreateWall(aGroup.transform, "A_Elbow_Wall", new Vector3(36f, WALL_HEIGHT * 0.5f, 24f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 14f));
            CreateWall(aGroup.transform, "A_Alley_Wall", new Vector3(26f, WALL_HEIGHT * 0.5f, 32f), new Vector3(18f, WALL_HEIGHT, WALL_THICKNESS));

            CreateWall(aGroup.transform, "A_Link_Top_Wall", new Vector3(14f, WALL_HEIGHT * 0.5f, 22f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 14f));
            CreateWall(aGroup.transform, "A_Link_Bot_Wall", new Vector3(14f, WALL_HEIGHT * 0.5f, 8f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 10f));
        }

        private static void BuildMid(Transform root)
        {
            GameObject midGroup = new GameObject("Mid_Lane");
            midGroup.transform.parent = root;

            CreateCoverBox(midGroup.transform, "Mid_Bottom_Box", new Vector3(0f, 1.25f, -22f), new Vector3(3.5f, 2.5f, 2.5f));
            CreateWall(midGroup.transform, "Mid_Bottom_Divider", new Vector3(-8f, WALL_HEIGHT * 0.5f, -22f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 14f));

            CreateWall(midGroup.transform, "Mid_Tiles_Wall", new Vector3(-6f, WALL_HEIGHT * 0.5f, -8f), new Vector3(12f, WALL_HEIGHT, WALL_THICKNESS));

            CreateCoverBox(midGroup.transform, "Mid_Courtyard_Pizza_Box", new Vector3(3f, 1.25f, 4f), new Vector3(3f, 2.5f, 3f));

            CreateWall(midGroup.transform, "Mid_Top_Ledge", new Vector3(0f, WALL_HEIGHT * 0.5f, 20f), new Vector3(12f, WALL_HEIGHT, 2f));
            CreateCoverBox(midGroup.transform, "Mid_Catwalk_Crate", new Vector3(8f, 1.25f, 14f), new Vector3(2.5f, 2.5f, 2.5f));
        }

        private static void BuildBSide(Transform root)
        {
            GameObject bGroup = new GameObject("B_Side_Lane");
            bGroup.transform.parent = root;

            CreateWall(bGroup.transform, "B_Main_Outer_Wall", new Vector3(-38f, WALL_HEIGHT * 0.5f, -10f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 42f));
            CreateWall(bGroup.transform, "B_Main_Inner_Wall", new Vector3(-22f, WALL_HEIGHT * 0.5f, -10f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 32f));

            CreateFloor(bGroup.transform, "B_Site_Floor", new Vector3(-26f, 0.01f, 20f), new Vector3(18f, 0.1f, 20f), s_siteBMat);

            GameObject bPillar = CreateCoverBox(bGroup.transform, "B_Center_Pillar_Shed", new Vector3(-26f, 2.25f, 20f), new Vector3(6f, 4.5f, 6f));
            if (s_wallMat != null) bPillar.GetComponent<Renderer>().sharedMaterial = s_wallMat;

            CreateWall(bGroup.transform, "B_Boba_Back_Wall", new Vector3(-26f, WALL_HEIGHT * 0.5f, 32f), new Vector3(18f, WALL_HEIGHT, WALL_THICKNESS));
            CreateWall(bGroup.transform, "B_Market_Wall_Divider", new Vector3(-14f, WALL_HEIGHT * 0.5f, 12f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 20f));

            CreateCoverBox(bGroup.transform, "B_Back_Crate_1", new Vector3(-33f, 1.25f, 26f), new Vector3(2.5f, 2.5f, 2.5f));
            CreateCoverBox(bGroup.transform, "B_Market_Cover_Box", new Vector3(-16f, 1.25f, 6f), new Vector3(3f, 2.5f, 2f));
        }

        private static GameObject CreateFloor(Transform parent, string name, Vector3 pos, Vector3 size, Material mat)
        {
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = name;
            floor.transform.parent = parent;
            floor.transform.position = pos;
            floor.transform.localScale = size;
            if (mat != null) floor.GetComponent<Renderer>().sharedMaterial = mat;
            return floor;
        }

        private static GameObject CreateWall(Transform parent, string name, Vector3 pos, Vector3 size)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.parent = parent;
            wall.transform.position = pos;
            wall.transform.localScale = size;
            if (s_wallMat != null) wall.GetComponent<Renderer>().sharedMaterial = s_wallMat;
            return wall;
        }

        private static GameObject CreateCoverBox(Transform parent, string name, Vector3 pos, Vector3 size)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.parent = parent;
            box.transform.position = pos;
            box.transform.localScale = size;
            if (s_coverMat != null) box.GetComponent<Renderer>().sharedMaterial = s_coverMat;
            return box;
        }

        private static GameObject CreatePlayerRigWithFullHUD(RoundManager roundManager, SpikeController spike, EconomyManager economy)
        {
            GameObject playerGo = new GameObject("Player_Agent");
            CharacterController cc = playerGo.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.4f;
            cc.center = new Vector3(0f, 0.9f, 0f);

            PlayerMovement movement = playerGo.AddComponent<PlayerMovement>();
            PlayerInputHandler input = playerGo.AddComponent<PlayerInputHandler>();
            Damageable damageable = playerGo.AddComponent<Damageable>();
            DashAbility dash = playerGo.AddComponent<DashAbility>();
            AbilityManager abilities = playerGo.AddComponent<AbilityManager>();

            GameObject camGo = new GameObject("FPS_Camera");
            camGo.transform.parent = playerGo.transform;
            camGo.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            Camera cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 80f;
            cam.nearClipPlane = 0.02f; // Low near-clip ensures viewmodel weapon & hands are never sliced
            camGo.AddComponent<AudioListener>();
            FPSCamera fpsCam = camGo.AddComponent<FPSCamera>();

            // Dedicated First-Person Weapon Camera (Layer 8) matching Valorant architecture
            const int WEAPON_LAYER = 8;
            cam.cullingMask = ~(1 << WEAPON_LAYER);

            GameObject weaponCamGo = new GameObject("FPS_Weapon_Camera");
            weaponCamGo.transform.parent = camGo.transform;
            weaponCamGo.transform.localPosition = Vector3.zero;
            weaponCamGo.transform.localRotation = Quaternion.identity;
            Camera weaponCam = weaponCamGo.AddComponent<Camera>();
            weaponCam.fieldOfView = 65f;
            weaponCam.nearClipPlane = 0.01f;
            weaponCam.farClipPlane = 10f;
            weaponCam.clearFlags = CameraClearFlags.Depth;
            weaponCam.depth = cam.depth + 1;
            weaponCam.cullingMask = 1 << WEAPON_LAYER;

            GameObject weaponGo = new GameObject("FPS_Weapon_Viewmodel");
            weaponGo.layer = WEAPON_LAYER;
            weaponGo.transform.parent = weaponCamGo.transform;
            weaponGo.transform.localPosition = new Vector3(0.245f, -0.145f, 0.55f);
            weaponGo.transform.localEulerAngles = new Vector3(-3.5f, -6.5f, 1.0f);
            WeaponController weapon = weaponGo.AddComponent<WeaponController>();
            FPSWeaponViewmodel viewmodel = weaponGo.AddComponent<FPSWeaponViewmodel>();

            // Load or create weapon data with PolyOne prefab
            WeaponData pistolData = AssetDatabase.LoadAssetAtPath<WeaponData>("Assets/Data/Weapons/Classic.asset");
            if (pistolData == null)
            {
                pistolData = ScriptableObject.CreateInstance<WeaponData>();
                GameObject pistolPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/PolyOne/Free Gun/Prefabs/FN_Five_Seven.prefab");
                pistolData.Initialize("Classic", WeaponCategory.Sidearm, 0, 0.148f, 78f, 26f, 22f, 12, 36, 1.5f, false, false, pistolPrefab);
            }

            SerializedObject weaponSO = new SerializedObject(weapon);
            weaponSO.FindProperty("_viewmodel").objectReferenceValue = viewmodel;
            weaponSO.ApplyModifiedProperties();

            weapon.EquipWeaponData(pistolData);

            // Pre-bake 3D gun model directly into scene viewmodel socket with calibrated meter scale
            if (pistolData != null && pistolData.WeaponPrefab != null)
            {
                viewmodel.AttachWeaponModel(pistolData.WeaponPrefab, pistolData.ViewmodelOffset, pistolData.ViewmodelEuler, pistolData.ViewmodelScale);
            }

            // Pre-bake procedural tactical arms & hands rig into viewmodel
            viewmodel.BuildProceduralHandsRig();

            // pMovSO doesn't have serialized fields for controller/inputHandler/cameraTransform since PlayerMovement uses GetComponent and parameters


            // Explicitly link PlayerInputHandler to FPSCamera
            SerializedObject pInpSO = new SerializedObject(input);
            pInpSO.FindProperty("_fpsCamera").objectReferenceValue = fpsCam;
            pInpSO.FindProperty("_movement").objectReferenceValue = movement;
            pInpSO.ApplyModifiedProperties();

            // 1. Cinemachine Setup
            CinemachineBrain brain = camGo.AddComponent<CinemachineBrain>();

            // Place Virtual Camera under playerGo (NOT camGo) to avoid circular CinemachineBrain hierarchy
            GameObject vcamGo = new GameObject("CM_FPS_VirtualCamera");
            vcamGo.transform.parent = playerGo.transform;
            vcamGo.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            CinemachineCamera cmCam = vcamGo.AddComponent<CinemachineCamera>();
            cmCam.Priority = 10;

            // Explicitly link FPSCamera references
            SerializedObject fpsCamSO = new SerializedObject(fpsCam);
            fpsCamSO.FindProperty("_characterBody").objectReferenceValue = playerGo.transform;
            fpsCamSO.FindProperty("_cameraTransform").objectReferenceValue = camGo.transform;
            fpsCamSO.FindProperty("_virtualCameraTransform").objectReferenceValue = vcamGo.transform;
            fpsCamSO.ApplyModifiedProperties();

            // 2. Tactical FPS Placeholder Character Model (Rendered ShadowsOnly for local player so it doesn't block FPS camera)
            AttachTacticalCharacterVisual(playerGo.transform, true, damageable);

            // ════════════════════════════════════════════════════════════════
            // ATTACH OFFICIAL 7-ZONE VALORANT UI TOOLKIT HUD
            // ════════════════════════════════════════════════════════════════
            UIDocument uiDoc = playerGo.AddComponent<UIDocument>();
            VisualTreeAsset uxmlAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/UI/ValorantHUD.uxml");
            if (uxmlAsset != null) uiDoc.visualTreeAsset = uxmlAsset;
            PanelSettings panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/UI Toolkit/PanelSettings.asset");
            if (panelSettings != null) uiDoc.panelSettings = panelSettings;

            ValorantHUDController vHud = playerGo.AddComponent<ValorantHUDController>();
            vHud.BindPlayer(damageable, weapon, abilities, roundManager, spike);

            // ════════════════════════════════════════════════════════════════
            // ATTACH VALORANT TACTICAL BUY MENU (UI TOOLKIT)
            // ════════════════════════════════════════════════════════════════
            GameObject buyMenuGo = new GameObject("BuyMenu_UIDocument");
            buyMenuGo.transform.parent = playerGo.transform;
            UIDocument buyMenuDoc = buyMenuGo.AddComponent<UIDocument>();
            VisualTreeAsset buyMenuUxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/UI/BuyMenu.uxml");
            if (buyMenuUxml != null) buyMenuDoc.visualTreeAsset = buyMenuUxml;
            if (panelSettings != null) buyMenuDoc.panelSettings = panelSettings;
            buyMenuDoc.sortingOrder = 100;

            BuyMenuController buyMenu = buyMenuGo.AddComponent<BuyMenuController>();
            buyMenu.BindPlayer(economy, weapon, damageable, input, roundManager, vHud);

            return playerGo;
        }

        private static void AttachTacticalCharacterVisual(Transform parent, bool isPlayer, Damageable damageable)
        {
            const string CHAR_PREFAB_PATH = "Assets/Characters/Placeholder/Prefabs/Placeholder_Character.prefab";
            GameObject charPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CHAR_PREFAB_PATH);
            if (charPrefab != null)
            {
                GameObject visual = Object.Instantiate(charPrefab, parent);
                visual.name = isPlayer ? "Player_Tactical_Model" : "Bot_Tactical_Model";
                visual.transform.localPosition = Vector3.zero;
                visual.transform.localRotation = Quaternion.identity;

                var hitboxSys = visual.GetComponent<VStrike.Characters.ModularHitboxSystem>();
                if (hitboxSys != null && damageable != null)
                {
                    hitboxSys.SetDamageable(damageable);
                }

                var pose = visual.GetComponent<VStrike.Characters.CharacterPoseController>();
                if (pose != null)
                {
                    pose.SetPose(VStrike.Characters.TacticalPose.RifleReady);
                }

                if (isPlayer)
                {
                    // For local player, only head & neck meshes cast shadows only to prevent FPS camera clipping,
                    // while the entire body, tactical armor, pouches, arms, legs, and boots remain fully visible in Scene view and when looking down!
                    var binding = visual.GetComponent<VStrike.Characters.CharacterModelBinding>();
                    if (binding != null && binding.HeadJoint != null)
                    {
                        foreach (var r in binding.HeadJoint.GetComponentsInChildren<Renderer>())
                        {
                            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
                        }
                    }
                }
            }
        }

        private static GameObject CreateAIBot(string name, Vector3 pos, Quaternion rot, Team team, BotRole role)
        {
            GameObject botGo = new GameObject(name);
            botGo.transform.position = pos;
            botGo.transform.rotation = rot;

            // Character Capsule Collider
            CapsuleCollider col = botGo.AddComponent<CapsuleCollider>();
            col.height = 1.8f;
            col.radius = 0.45f;
            col.center = new Vector3(0f, 0.9f, 0f);

            AIAgentController agent = botGo.AddComponent<AIAgentController>();
            agent.SetTeam(team);

            AIPerception perception = botGo.AddComponent<AIPerception>();
            Damageable damageable = botGo.AddComponent<Damageable>();

            // Attach Modular Tactical Character Model (with 17 Hitboxes & Rifle Ready Pose)
            AttachTacticalCharacterVisual(botGo.transform, false, damageable);

            UnityEngine.AI.NavMeshAgent nav = botGo.AddComponent<UnityEngine.AI.NavMeshAgent>();
            if (nav != null)
            {
                nav.speed = 4.2f;
                nav.stoppingDistance = 4f;
            }

            AIBotBrain brain = botGo.AddComponent<AIBotBrain>();

            return botGo;
        }
    }
}
#endif
