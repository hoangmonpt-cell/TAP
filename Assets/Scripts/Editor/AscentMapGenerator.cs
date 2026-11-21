#if UNITY_EDITOR
using System.Collections.Generic;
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

namespace VStrike.Editor
{
    /// <summary>
    /// Procedurally builds the iconic 3-lane tactical map 'Ascent' (Valorant style) entirely from C# code.
    /// Lanes:
    /// - Attacker Side Spawn (South, Z = -50)
    /// - Defender Side Spawn (North, Z = +50)
    /// - Lane 1 (East): A Lobby -> A Main -> A Site (with A Alley & A Elbow)
    /// - Lane 2 (Center): Mid Bottom -> Mid Tiles / Mid Courtyard -> Mid Top -> A Link / B Market
    /// - Lane 3 (West): B Lobby -> B Main -> B Site (with B Boba & Pillar)
    /// </summary>
    public static class AscentMapGenerator
    {
        private const string SCENE_PATH = "Assets/Scenes/AscentTacticalMap.unity";
        private const float WALL_HEIGHT = 4.5f;
        private const float WALL_THICKNESS = 1.0f;

        private static Material s_floorMat;
        private static Material s_wallMat;
        private static Material s_siteAMat;
        private static Material s_siteBMat;
        private static Material s_coverMat;

        [MenuItem("V-Strike/Generate Ascent Tactical Map")]
        public static void GenerateAscentMap()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            InitializeMaterials();

            GameObject mapRoot = new GameObject("Ascent_Map_Root");

            // 1. Directional Sun Light & Sky Ambiance
            GameObject sunGo = new GameObject("Sun_DirectionalLight");
            sunGo.transform.parent = mapRoot.transform;
            Light sunLight = sunGo.AddComponent<Light>();
            sunLight.type = LightType.Directional;
            sunLight.color = new Color(1f, 0.97f, 0.92f);
            sunLight.intensity = 1.35f;
            sunLight.shadows = LightShadows.Soft;
            sunGo.transform.rotation = Quaternion.Euler(52f, -38f, 0f);

            // 2. Base Mega Ground
            CreateFloor(mapRoot.transform, "Main_Ground_Bed", new Vector3(0f, -0.1f, 0f), new Vector3(120f, 0.2f, 120f), s_floorMat);

            // 3. Build Outer Boundary Walls (100x110m)
            BuildOuterPerimeter(mapRoot.transform);

            // 4. Build Attacker & Defender Spawns
            BuildSpawns(mapRoot.transform);

            // 5. Build Lane 1: A Side (A Lobby, A Main, A Site, A Alley, A Elbow, A Link)
            BuildASide(mapRoot.transform, out Transform siteATarget);

            // 6. Build Lane 2: Mid (Mid Bottom, Mid Tiles, Mid Courtyard, Mid Top)
            BuildMid(mapRoot.transform);

            // 7. Build Lane 3: B Side (B Lobby, B Main, B Site, B Boba, B Market)
            BuildBSide(mapRoot.transform, out Transform siteBTarget);

            // 8. Place Spike Plant Zones & Spike
            GameObject siteAZone = new GameObject("Zone_Site_A");
            siteAZone.transform.parent = mapRoot.transform;
            siteAZone.transform.position = new Vector3(25f, 0f, 20f);
            PlantZone pzA = siteAZone.AddComponent<PlantZone>();
            BoxCollider bcolA = siteAZone.AddComponent<BoxCollider>();
            bcolA.isTrigger = true;
            bcolA.size = new Vector3(14f, 4f, 14f);

            GameObject siteBZone = new GameObject("Zone_Site_B");
            siteBZone.transform.parent = mapRoot.transform;
            siteBZone.transform.position = new Vector3(-25f, 0f, 20f);
            PlantZone pzB = siteBZone.AddComponent<PlantZone>();
            BoxCollider bcolB = siteBZone.AddComponent<BoxCollider>();
            bcolB.isTrigger = true;
            bcolB.size = new Vector3(14f, 4f, 14f);

            // 9. Spike Device in B Site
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

            // 11. Spawn Player in Attacker Spawn (Looking North toward Mid & Sites)
            GameObject player = CreatePlayerRig();
            player.transform.position = new Vector3(0f, 1f, -42f);
            player.transform.rotation = Quaternion.identity;

            // 12. Spawn 3 Bot Defenders at Tactical Chokepoints
            CreateAIBot("Bot_A_Site_Anchor", new Vector3(25f, 1f, 24f), Team.Defenders, BotRole.Sentinel);
            CreateAIBot("Bot_Mid_Sniper", new Vector3(0f, 1f, 32f), Team.Defenders, BotRole.Duelist);
            CreateAIBot("Bot_B_Site_Defender", new Vector3(-25f, 1f, 25f), Team.Defenders, BotRole.Controller);

            // Save Scene
            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            {
                AssetDatabase.CreateFolder("Assets", "Scenes");
            }

            EditorSceneManager.SaveScene(scene, SCENE_PATH);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"<color=green>[V-Strike]</color> Successfully built full Ascent Tactical Map at: {SCENE_PATH}");
        }

        private static void InitializeMaterials()
        {
            Shader standardShader = Shader.Find("Universal Render Pipeline/Lit");
            if (standardShader == null) standardShader = Shader.Find("Standard");

            s_floorMat = new Material(standardShader) { name = "Mat_Ascent_Floor", color = new Color(0.35f, 0.37f, 0.40f) };
            s_wallMat = new Material(standardShader) { name = "Mat_Ascent_Wall", color = new Color(0.22f, 0.24f, 0.27f) };
            s_siteAMat = new Material(standardShader) { name = "Mat_Site_A", color = new Color(0.85f, 0.35f, 0.30f) };
            s_siteBMat = new Material(standardShader) { name = "Mat_Site_B", color = new Color(0.25f, 0.55f, 0.85f) };
            s_coverMat = new Material(standardShader) { name = "Mat_Cover_Crate", color = new Color(0.68f, 0.55f, 0.38f) };
        }

        private static void BuildOuterPerimeter(Transform root)
        {
            // North, South, East, West Map Boundaries
            CreateWall(root, "Bound_North", new Vector3(0f, WALL_HEIGHT * 0.5f, 55f), new Vector3(90f, WALL_HEIGHT, WALL_THICKNESS));
            CreateWall(root, "Bound_South", new Vector3(0f, WALL_HEIGHT * 0.5f, -55f), new Vector3(90f, WALL_HEIGHT, WALL_THICKNESS));
            CreateWall(root, "Bound_East", new Vector3(45f, WALL_HEIGHT * 0.5f, 0f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 110f));
            CreateWall(root, "Bound_West", new Vector3(-45f, WALL_HEIGHT * 0.5f, 0f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 110f));
        }

        private static void BuildSpawns(Transform root)
        {
            // Attacker Spawn Courtyard (South: X: [-20, 20], Z: [-52, -35])
            CreateWall(root, "AtkSpawn_Wall_L", new Vector3(-20f, WALL_HEIGHT * 0.5f, -44f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 18f));
            CreateWall(root, "AtkSpawn_Wall_R", new Vector3(20f, WALL_HEIGHT * 0.5f, -44f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 18f));

            // Defender Spawn (North: X: [-22, 22], Z: [38, 54])
            CreateWall(root, "DefSpawn_Wall_Back", new Vector3(0f, WALL_HEIGHT * 0.5f, 40f), new Vector3(30f, WALL_HEIGHT, 2f));
            CreateCoverBox(root, "DefSpawn_Center_Block", new Vector3(0f, 1.5f, 46f), new Vector3(6f, 3f, 4f));
        }

        private static void BuildASide(Transform root, out Transform siteTarget)
        {
            GameObject aGroup = new GameObject("A_Side_Lane");
            aGroup.transform.parent = root;

            // 1. A Lobby & A Main Corridor (X = 22 to 36, Z = -35 to 5)
            CreateWall(aGroup.transform, "A_Main_Outer_Wall", new Vector3(38f, WALL_HEIGHT * 0.5f, -10f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 40f));
            CreateWall(aGroup.transform, "A_Main_Inner_Wall", new Vector3(22f, WALL_HEIGHT * 0.5f, -10f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 30f));

            // 2. A Site Courtyard Floor (X = 18 to 36, Z = 10 to 32)
            GameObject aSiteFloor = CreateFloor(aGroup.transform, "A_Site_Floor", new Vector3(26f, 0f, 20f), new Vector3(18f, 0.1f, 20f), s_siteAMat);
            siteTarget = aSiteFloor.transform;

            // 3. A Site Generator & Double Radianite Crates
            CreateCoverBox(aGroup.transform, "A_Generator", new Vector3(20f, 1.8f, 24f), new Vector3(4.5f, 3.6f, 3f));
            CreateCoverBox(aGroup.transform, "A_Radianite_Box_1", new Vector3(28f, 1.25f, 16f), new Vector3(2.5f, 2.5f, 2.5f));
            CreateCoverBox(aGroup.transform, "A_Radianite_Box_2", new Vector3(28f, 2.75f, 16f), new Vector3(2.2f, 1.5f, 2.2f));

            // 4. A Elbow (Góc khuỷu tay bảo vệ) & A Alley
            CreateWall(aGroup.transform, "A_Elbow_Wall", new Vector3(36f, WALL_HEIGHT * 0.5f, 24f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 12f));
            CreateWall(aGroup.transform, "A_Alley_Wall", new Vector3(26f, WALL_HEIGHT * 0.5f, 32f), new Vector3(16f, WALL_HEIGHT, WALL_THICKNESS));

            // 5. A Link (Nối Mid sang A Site)
            CreateWall(aGroup.transform, "A_Link_Top_Wall", new Vector3(14f, WALL_HEIGHT * 0.5f, 22f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 14f));
            CreateWall(aGroup.transform, "A_Link_Bot_Wall", new Vector3(14f, WALL_HEIGHT * 0.5f, 8f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 10f));
        }

        private static void BuildMid(Transform root)
        {
            GameObject midGroup = new GameObject("Mid_Lane");
            midGroup.transform.parent = root;

            // 1. Mid Bottom (Z = -30 to -10)
            CreateCoverBox(midGroup.transform, "Mid_Bottom_Box", new Vector3(0f, 1.25f, -22f), new Vector3(3.5f, 2.5f, 2.5f));
            CreateWall(midGroup.transform, "Mid_Bottom_Divider", new Vector3(-8f, WALL_HEIGHT * 0.5f, -22f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 14f));

            // 2. Mid Tiles (Khu gạch nối Mid sang B Market)
            CreateWall(midGroup.transform, "Mid_Tiles_Wall", new Vector3(-6f, WALL_HEIGHT * 0.5f, -8f), new Vector3(12f, WALL_HEIGHT, WALL_THICKNESS));

            // 3. Mid Courtyard (Sân trung tâm rộng lớn, đấu súng ngắm)
            CreateCoverBox(midGroup.transform, "Mid_Courtyard_Pizza_Box", new Vector3(3f, 1.25f, 4f), new Vector3(3f, 2.5f, 3f));

            // 4. Mid Top (Tháp Mid trên kết nối Defender Spawn)
            CreateWall(midGroup.transform, "Mid_Top_Ledge", new Vector3(0f, WALL_HEIGHT * 0.5f, 20f), new Vector3(12f, WALL_HEIGHT, 2f));
            CreateCoverBox(midGroup.transform, "Mid_Catwalk_Crate", new Vector3(8f, 1.25f, 14f), new Vector3(2.5f, 2.5f, 2.5f));
        }

        private static void BuildBSide(Transform root, out Transform siteTarget)
        {
            GameObject bGroup = new GameObject("B_Side_Lane");
            bGroup.transform.parent = root;

            // 1. B Lobby & B Main (X = -22 to -38, Z = -35 to 5)
            CreateWall(bGroup.transform, "B_Main_Outer_Wall", new Vector3(-38f, WALL_HEIGHT * 0.5f, -10f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 40f));
            CreateWall(bGroup.transform, "B_Main_Inner_Wall", new Vector3(-22f, WALL_HEIGHT * 0.5f, -10f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 30f));

            // 2. B Site Courtyard Floor (X = -18 to -36, Z = 10 to 32)
            GameObject bSiteFloor = CreateFloor(bGroup.transform, "B_Site_Floor", new Vector3(-26f, 0f, 20f), new Vector3(18f, 0.1f, 20f), s_siteBMat);
            siteTarget = bSiteFloor.transform;

            // 3. Central Shed / B Site Pillar (Cột trụ vuông trung tâm đặc trưng của Ascent B Site)
            GameObject bPillar = CreateCoverBox(bGroup.transform, "B_Center_Pillar_Shed", new Vector3(-26f, 2.25f, 20f), new Vector3(6f, 4.5f, 6f));
            if (s_wallMat != null) bPillar.GetComponent<Renderer>().sharedMaterial = s_wallMat;

            // 4. B Boba (Cửa thông hậu) & B Market
            CreateWall(bGroup.transform, "B_Boba_Back_Wall", new Vector3(-26f, WALL_HEIGHT * 0.5f, 32f), new Vector3(16f, WALL_HEIGHT, WALL_THICKNESS));
            CreateWall(bGroup.transform, "B_Market_Wall_Divider", new Vector3(-14f, WALL_HEIGHT * 0.5f, 12f), new Vector3(WALL_THICKNESS, WALL_HEIGHT, 20f));

            // 5. B Site Back Crates & Lane Defenses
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

        private static GameObject CreatePlayerRig()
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

            GameObject canvasGo = new GameObject("Tactical_HUD_Canvas");
            canvasGo.transform.parent = playerGo.transform;
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();

            TacticalHUDController hud = canvasGo.AddComponent<TacticalHUDController>();

            GameObject crosshairGo = new GameObject("Crosshair_Dynamic");
            crosshairGo.transform.parent = canvasGo.transform;
            RectTransform crosshairRect = crosshairGo.AddComponent<RectTransform>();
            crosshairRect.anchoredPosition = Vector2.zero;
            CrosshairDynamic crosshair = crosshairGo.AddComponent<CrosshairDynamic>();
            crosshair.BindWeapon(weapon);

            GameObject hitMarkerGo = new GameObject("HitMarker_UI");
            hitMarkerGo.transform.parent = canvasGo.transform;
            Image markerImg = hitMarkerGo.AddComponent<Image>();
            markerImg.color = Color.white;
            HitMarkerUI hitMarker = hitMarkerGo.AddComponent<HitMarkerUI>();

            return playerGo;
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
