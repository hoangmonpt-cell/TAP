#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using VStrike.Player;
using VStrike.Weapons;
using VStrike.Combat;
using VStrike.Abilities;
using VStrike.Round;
using VStrike.AI;
using VStrike.UI;
using Unity.AI.Navigation;

namespace VStrike.Editor
{
    /// <summary>
    /// Procedurally builds the iconic 3-lane tactical map 'Ascent' (Valorant style) entirely from C# code.
    /// Integrates a fully styled, production-grade Tactical UI/UX HUD directly in the Scene:
    /// - Top Bar: Round Timer, Win/Loss Phase status, Team Alive counters, Agent Banner.
    /// - Center: Dynamic Reticle (4-bar crosshair), Hit-Marker X with Headshot Gold flash.
    /// - Bottom Left: Health bar (100 HP), Heavy Shield bar (50 Armor), Agent Avatar chibi portrait in golden badge ring.
    /// - Bottom Right: Weapon Icon, Ammo (25 / 75), Dynamic Reload Progress bar.
    /// - Bottom Center: Ability cooldown boxes ([Q] Dash icon, [E] Smoke counter charges).
    /// - Center Interaction: Hold [F] Spike Plant / Defuse circular radial progress.
    /// </summary>
    public static class AscentMapGenerator
    {
        private const string SCENE_PATH = "Assets/Scenes/AscentTacticalMap.unity";
        private const string MAT_DIR = "Assets/Materials/Ascent";
        private const float WALL_HEIGHT = 4.5f;
        private const float WALL_THICKNESS = 1.2f;

        private static Material s_floorMat;
        private static Material s_wallMat;
        private static Material s_siteAMat;
        private static Material s_siteBMat;
        private static Material s_coverMat;

        [MenuItem("V-Strike/Generate Ascent Tactical Map")]
        public static void GenerateAscentMap()
        {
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

            // 10. Round Manager
            GameObject roundMgrGo = new GameObject("RoundManager");
            roundMgrGo.transform.parent = mapRoot.transform;
            RoundManager roundManager = roundMgrGo.AddComponent<RoundManager>();

            // 11. Player Setup & Full Tactical HUD
            GameObject player = CreatePlayerRigWithFullHUD(roundManager, spike);
            player.transform.position = new Vector3(0f, 1f, -42f);
            player.transform.rotation = Quaternion.identity;

            // 12. 3 Defender AI Bots holding Chokepoints
            CreateAIBot("Bot_A_Site_Anchor", new Vector3(25f, 1f, 24f), Team.Defenders, BotRole.Sentinel);
            CreateAIBot("Bot_Mid_Sniper", new Vector3(0f, 1f, 28f), Team.Defenders, BotRole.Duelist);
            CreateAIBot("Bot_B_Site_Defender", new Vector3(-25f, 1f, 25f), Team.Defenders, BotRole.Controller);

            // 13. Auto-bake NavMesh for AI Navigation
            NavMeshSurface navSurface = mapRoot.AddComponent<NavMeshSurface>();
            navSurface.collectObjects = CollectObjects.All;
            navSurface.BuildNavMesh();

            // Save Scene
            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            {
                AssetDatabase.CreateFolder("Assets", "Scenes");
            }

            EditorSceneManager.SaveScene(scene, SCENE_PATH);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"<color=green>[V-Strike]</color> Successfully built full Ascent Tactical Map with Complete HUD at: {SCENE_PATH}");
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

        private static GameObject CreatePlayerRigWithFullHUD(RoundManager roundManager, SpikeController spike)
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
            camGo.AddComponent<AudioListener>();
            FPSCamera fpsCam = camGo.AddComponent<FPSCamera>();

            GameObject weaponGo = new GameObject("Vandal_Rifle");
            weaponGo.transform.parent = camGo.transform;
            weaponGo.transform.localPosition = new Vector3(0.25f, -0.2f, 0.5f);
            WeaponController weapon = weaponGo.AddComponent<WeaponController>();

            WeaponData vandalData = ScriptableObject.CreateInstance<WeaponData>();
            vandalData.Initialize("Vandal", 0.105f, 160f, 40f, 34f, 25, 75, 2.2f);
            weapon.EquipWeaponData(vandalData);

            SerializedObject pMovSO = new SerializedObject(movement);
            pMovSO.FindProperty("_characterController").objectReferenceValue = cc;
            pMovSO.FindProperty("_inputHandler").objectReferenceValue = input;
            pMovSO.FindProperty("_cameraTransform").objectReferenceValue = camGo.transform;
            pMovSO.ApplyModifiedProperties();

            // ════════════════════════════════════════════════════════════════
            // BUILD MASTER TACTICAL UI / UX CANVAS
            // ════════════════════════════════════════════════════════════════
            GameObject canvasGo = new GameObject("Tactical_Master_HUD");
            canvasGo.transform.parent = playerGo.transform;
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            TacticalHUDController hud = canvasGo.AddComponent<TacticalHUDController>();

            // Load UI Textures
            Sprite avatarSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Textures/avatar_agent.jpg");
            Sprite ringSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Textures/avatar_badge_ring.jpg");
            Sprite bannerBgSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Textures/hud_banner_bg.jpg");

            // 1. TOP BAR: Timer & Round Status (Top Center)
            GameObject topBar = CreateUIElement("TopBar_Center", canvasGo.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -40f), new Vector2(360f, 70f));
            if (bannerBgSprite != null)
            {
                Image topBg = topBar.AddComponent<Image>();
                topBg.sprite = bannerBgSprite;
                topBg.type = Image.Type.Sliced;
                topBg.color = new Color(0.12f, 0.14f, 0.18f, 0.92f);
            }

            GameObject timerGo = CreateUIText("RoundTimer_Text", topBar.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 6f), new Vector2(200f, 40f));
            TextMeshProUGUI timerTmp = timerGo.GetComponent<TextMeshProUGUI>();
            timerTmp.text = "01:40";
            timerTmp.fontSize = 32f;
            timerTmp.fontStyle = FontStyles.Bold;
            timerTmp.alignment = TextAlignmentOptions.Center;
            timerTmp.color = Color.white;

            GameObject phaseGo = CreateUIText("Phase_Text", topBar.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -18f), new Vector2(250f, 25f));
            TextMeshProUGUI phaseTmp = phaseGo.GetComponent<TextMeshProUGUI>();
            phaseTmp.text = "ACTION PHASE";
            phaseTmp.fontSize = 14f;
            phaseTmp.alignment = TextAlignmentOptions.Center;
            phaseTmp.color = new Color(0.85f, 0.75f, 0.35f);

            // 2. BOTTOM LEFT: Vitals & Chibi Avatar
            GameObject vitalsPanel = CreateUIElement("Vitals_Panel", canvasGo.transform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(170f, 90f), new Vector2(320f, 120f));

            // Avatar Ring & Portrait
            GameObject avatarContainer = CreateUIElement("Avatar_Badge", vitalsPanel.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(-100f, 0f), new Vector2(100f, 100f));
            if (avatarSprite != null)
            {
                GameObject agentImgGo = CreateUIElement("Agent_Portrait", avatarContainer.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(80f, 80f));
                Image agentImg = agentImgGo.AddComponent<Image>();
                agentImg.sprite = avatarSprite;
            }
            if (ringSprite != null)
            {
                GameObject ringImgGo = CreateUIElement("Golden_Ring", avatarContainer.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(98f, 98f));
                Image ringImg = ringImgGo.AddComponent<Image>();
                ringImg.sprite = ringSprite;
            }

            // Health Slider & Number
            GameObject hpTextGo = CreateUIText("Health_Value", vitalsPanel.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -20f), new Vector2(100f, 36f));
            TextMeshProUGUI hpTmp = hpTextGo.GetComponent<TextMeshProUGUI>();
            hpTmp.text = "100";
            hpTmp.fontSize = 32f;
            hpTmp.fontStyle = FontStyles.Bold;
            hpTmp.color = new Color(0.2f, 0.95f, 0.55f);

            Slider hpSlider = CreateSimpleBar("Health_Bar", vitalsPanel.transform, new Vector2(20f, -42f), new Vector2(180f, 12f), new Color(0.18f, 0.85f, 0.45f));

            // Armor Slider & Number
            GameObject armorTextGo = CreateUIText("Armor_Value", vitalsPanel.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -62f), new Vector2(80f, 26f));
            TextMeshProUGUI armorTmp = armorTextGo.GetComponent<TextMeshProUGUI>();
            armorTmp.text = "50";
            armorTmp.fontSize = 20f;
            armorTmp.color = new Color(0.35f, 0.75f, 1.0f);

            Slider armorSlider = CreateSimpleBar("Armor_Bar", vitalsPanel.transform, new Vector2(20f, -76f), new Vector2(180f, 8f), new Color(0.3f, 0.7f, 1f));

            // 3. BOTTOM RIGHT: Weapon & Ammo HUD
            GameObject weaponPanel = CreateUIElement("Weapon_Panel", canvasGo.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-160f, 80f), new Vector2(260f, 100f));

            GameObject weaponTitleGo = CreateUIText("Weapon_Name", weaponPanel.transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-40f, -10f), new Vector2(180f, 25f));
            TextMeshProUGUI wNameTmp = weaponTitleGo.GetComponent<TextMeshProUGUI>();
            wNameTmp.text = "VANDAL";
            wNameTmp.fontSize = 20f;
            wNameTmp.alignment = TextAlignmentOptions.Right;
            wNameTmp.fontStyle = FontStyles.Bold;
            wNameTmp.color = new Color(0.9f, 0.85f, 0.7f);

            GameObject ammoTextGo = CreateUIText("Ammo_Counter", weaponPanel.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-40f, -15f), new Vector2(220f, 45f));
            TextMeshProUGUI ammoTmp = ammoTextGo.GetComponent<TextMeshProUGUI>();
            ammoTmp.text = "25 / 75";
            ammoTmp.fontSize = 36f;
            ammoTmp.alignment = TextAlignmentOptions.Right;
            ammoTmp.fontStyle = FontStyles.Bold;
            ammoTmp.color = Color.white;

            Slider reloadBar = CreateSimpleBar("Reload_Bar", weaponPanel.transform, new Vector2(-40f, -48f), new Vector2(180f, 6f), new Color(1f, 0.75f, 0.2f));
            reloadBar.gameObject.SetActive(false);

            // 4. BOTTOM CENTER: Ability Icons & Cooldowns
            GameObject abilityPanel = CreateUIElement("Ability_Panel", canvasGo.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 65f), new Vector2(240f, 70f));

            GameObject dashBox = CreateUIElement("Dash_Slot", abilityPanel.transform, new Vector2(0.3f, 0.5f), new Vector2(0.3f, 0.5f), Vector2.zero, new Vector2(65f, 65f));
            Image dashBg = dashBox.AddComponent<Image>();
            dashBg.color = new Color(0.15f, 0.18f, 0.24f, 0.85f);
            GameObject dashTxtGo = CreateUIText("Dash_Text", dashBox.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            TextMeshProUGUI dashTmp = dashTxtGo.GetComponent<TextMeshProUGUI>();
            dashTmp.text = "[Q]\nDash";
            dashTmp.fontSize = 14f;
            dashTmp.alignment = TextAlignmentOptions.Center;
            dashTmp.color = Color.white;

            GameObject smokeBox = CreateUIElement("Smoke_Slot", abilityPanel.transform, new Vector2(0.7f, 0.5f), new Vector2(0.7f, 0.5f), Vector2.zero, new Vector2(65f, 65f));
            Image smokeBg = smokeBox.AddComponent<Image>();
            smokeBg.color = new Color(0.15f, 0.18f, 0.24f, 0.85f);
            GameObject smokeTxtGo = CreateUIText("Smoke_Text", smokeBox.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            TextMeshProUGUI smokeTmp = smokeTxtGo.GetComponent<TextMeshProUGUI>();
            smokeTmp.text = "[E]\nSmoke (1)";
            smokeTmp.fontSize = 14f;
            smokeTmp.alignment = TextAlignmentOptions.Center;
            smokeTmp.color = Color.white;

            // 5. CENTER: Dynamic Crosshair (4-bars)
            GameObject crosshairGo = CreateUIElement("Dynamic_Crosshair", canvasGo.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(40f, 40f));
            CrosshairDynamic crosshair = crosshairGo.AddComponent<CrosshairDynamic>();

            RectTransform topBarCross = CreateCrosshairLine("Top_Line", crosshairGo.transform, new Vector2(0f, 8f), new Vector2(2f, 8f));
            RectTransform botBarCross = CreateCrosshairLine("Bot_Line", crosshairGo.transform, new Vector2(0f, -8f), new Vector2(2f, 8f));
            RectTransform leftBarCross = CreateCrosshairLine("Left_Line", crosshairGo.transform, new Vector2(-8f, 0f), new Vector2(8f, 2f));
            RectTransform rightBarCross = CreateCrosshairLine("Right_Line", crosshairGo.transform, new Vector2(8f, 0f), new Vector2(8f, 2f));

            SerializedObject crossSO = new SerializedObject(crosshair);
            crossSO.FindProperty("_topLine").objectReferenceValue = topBarCross;
            crossSO.FindProperty("_bottomLine").objectReferenceValue = botBarCross;
            crossSO.FindProperty("_leftLine").objectReferenceValue = leftBarCross;
            crossSO.FindProperty("_rightLine").objectReferenceValue = rightBarCross;
            crossSO.ApplyModifiedProperties();
            crosshair.BindWeapon(weapon);

            // 6. CENTER: Hit-Marker X
            GameObject hitMarkerGo = CreateUIElement("HitMarker_UI", canvasGo.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(24f, 24f));
            Image markerImg = hitMarkerGo.AddComponent<Image>();
            markerImg.color = Color.white;
            HitMarkerUI hitMarker = hitMarkerGo.AddComponent<HitMarkerUI>();
            SerializedObject hitSO = new SerializedObject(hitMarker);
            hitSO.FindProperty("_markerImage").objectReferenceValue = markerImg;
            hitSO.ApplyModifiedProperties();

            // 7. CENTER INTERACTION / SPIKE PROGRESS
            GameObject interactPanel = CreateUIElement("Interaction_Progress_Panel", canvasGo.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -90f), new Vector2(300f, 60f));
            interactPanel.SetActive(false);
            Slider interactSlider = CreateSimpleBar("Plant_Defuse_Bar", interactPanel.transform, Vector2.zero, new Vector2(260f, 14f), new Color(1f, 0.85f, 0.2f));
            GameObject interactPromptGo = CreateUIText("Interact_Prompt", interactPanel.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, 20f), new Vector2(280f, 25f));
            TextMeshProUGUI interactTmp = interactPromptGo.GetComponent<TextMeshProUGUI>();
            interactTmp.text = "PLANTING SPIKE [HOLD F]";
            interactTmp.fontSize = 16f;
            interactTmp.alignment = TextAlignmentOptions.Center;
            interactTmp.fontStyle = FontStyles.Bold;
            interactTmp.color = Color.white;

            // Connect Serialized Properties on TacticalHUDController
            SerializedObject hudSO = new SerializedObject(hud);
            hudSO.FindProperty("_healthText").objectReferenceValue = hpTmp;
            hudSO.FindProperty("_healthSlider").objectReferenceValue = hpSlider;
            hudSO.FindProperty("_armorText").objectReferenceValue = armorTmp;
            hudSO.FindProperty("_armorSlider").objectReferenceValue = armorSlider;
            hudSO.FindProperty("_ammoText").objectReferenceValue = ammoTmp;
            hudSO.FindProperty("_reloadSlider").objectReferenceValue = reloadBar;
            hudSO.FindProperty("_smokeChargesText").objectReferenceValue = smokeTmp;
            hudSO.FindProperty("_dashCooldownText").objectReferenceValue = dashTmp;
            hudSO.FindProperty("_roundTimerText").objectReferenceValue = timerTmp;
            hudSO.FindProperty("_phaseText").objectReferenceValue = phaseTmp;
            hudSO.FindProperty("_interactionPanel").objectReferenceValue = interactPanel;
            hudSO.FindProperty("_interactionProgressSlider").objectReferenceValue = interactSlider;
            hudSO.FindProperty("_interactionPromptText").objectReferenceValue = interactTmp;
            hudSO.FindProperty("_crosshair").objectReferenceValue = crosshair;
            hudSO.FindProperty("_hitMarker").objectReferenceValue = hitMarker;
            hudSO.ApplyModifiedProperties();

            // Bind HUD directly to player components
            hud.BindPlayer(damageable, weapon, abilities, roundManager, spike);

            return playerGo;
        }

        private static GameObject CreateUIElement(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;
            return go;
        }

        private static GameObject CreateUIText(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size)
        {
            GameObject go = CreateUIElement(name, parent, anchorMin, anchorMax, anchoredPos, size);
            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.raycastTarget = false;
            return go;
        }

        private static RectTransform CreateCrosshairLine(string name, Transform parent, Vector2 pos, Vector2 size)
        {
            GameObject line = CreateUIElement(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, size);
            Image img = line.AddComponent<Image>();
            img.color = new Color(0.2f, 1f, 0.4f, 0.95f); // Bright Tactical Green
            img.raycastTarget = false;
            return line.GetComponent<RectTransform>();
        }

        private static Slider CreateSimpleBar(string name, Transform parent, Vector2 anchoredPos, Vector2 size, Color fillColor)
        {
            GameObject barGo = CreateUIElement(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), anchoredPos, size);
            Slider slider = barGo.AddComponent<Slider>();

            // Background
            GameObject bgGo = CreateUIElement("Background", barGo.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Image bgImg = bgGo.AddComponent<Image>();
            bgImg.color = new Color(0.1f, 0.12f, 0.15f, 0.8f);

            // Fill Area
            GameObject fillArea = CreateUIElement("Fill Area", barGo.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            GameObject fillGo = CreateUIElement("Fill", fillArea.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Image fillImg = fillGo.AddComponent<Image>();
            fillImg.color = fillColor;

            slider.targetGraphic = fillImg;
            slider.fillRect = fillGo.GetComponent<RectTransform>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 1f;

            return slider;
        }

        private static GameObject CreateAIBot(string name, Vector3 pos, Team team, BotRole role)
        {
            GameObject botGo = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            botGo.name = name;
            botGo.transform.position = pos;

            UnityEngine.AI.NavMeshAgent nav = botGo.AddComponent<UnityEngine.AI.NavMeshAgent>();
            nav.speed = 4.2f;
            nav.stoppingDistance = 4f;

            AIAgentController agent = botGo.AddComponent<AIAgentController>();
            agent.SetTeam(team);

            AIPerception perception = botGo.AddComponent<AIPerception>();
            Damageable damageable = botGo.AddComponent<Damageable>();

            GameObject headGo = new GameObject("Head_Hitbox");
            headGo.transform.parent = botGo.transform;
            headGo.transform.localPosition = new Vector3(0f, 0.7f, 0f);
            SphereCollider headCol = headGo.AddComponent<SphereCollider>();
            headCol.radius = 0.25f;
            HitboxComponent headHitbox = headGo.AddComponent<HitboxComponent>();

            AIBotBrain brain = botGo.AddComponent<AIBotBrain>();

            return botGo;
        }
    }
}
#endif
