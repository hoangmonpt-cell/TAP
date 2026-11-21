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

namespace VStrike.Editor
{
    public static class SceneSetupBuilder
    {
        private const string SCENE_PATH = "Assets/Scenes/MainCombatDemo.unity";

        [MenuItem("V-Strike/Build Main Combat Demo Scene")]
        public static void BuildDemoScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("[V-Strike] Cannot build scene during Play Mode. Exit Play Mode first.");
                return;
            }
            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            {
                AssetDatabase.CreateFolder("Assets", "Scenes");
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 1. Lighting
            GameObject sunGo = new GameObject("Directional Light");
            Light sunLight = sunGo.AddComponent<Light>();
            sunLight.type = LightType.Directional;
            sunLight.color = new Color(1f, 0.96f, 0.88f);
            sunLight.intensity = 1.2f;
            sunGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            // 2. Tactical Floor (60x60m)
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Floor_Main";
            floor.transform.position = Vector3.zero;
            floor.transform.localScale = new Vector3(6f, 1f, 6f);

            // 3. Tactical Obstacles & Perimeter Walls
            CreateCoverBox("Cover_Center_A", new Vector3(-8f, 1.25f, 10f), new Vector3(4f, 2.5f, 1.5f));
            CreateCoverBox("Cover_Center_B", new Vector3(8f, 1.25f, 10f), new Vector3(4f, 2.5f, 1.5f));
            CreateCoverBox("Wall_Long_Divider", new Vector3(0f, 2f, 15f), new Vector3(1f, 4f, 12f));

            CreateCoverBox("Wall_North", new Vector3(0f, 2.5f, 30f), new Vector3(60f, 5f, 1f));
            CreateCoverBox("Wall_South", new Vector3(0f, 2.5f, -30f), new Vector3(60f, 5f, 1f));
            CreateCoverBox("Wall_East", new Vector3(30f, 2.5f, 0f), new Vector3(1f, 5f, 60f));
            CreateCoverBox("Wall_West", new Vector3(-30f, 2.5f, 0f), new Vector3(1f, 5f, 60f));

            // 4. Plant Sites
            GameObject siteAGo = new GameObject("Site_A_Zone");
            siteAGo.transform.position = new Vector3(-18f, 0f, 20f);
            PlantZone siteA = siteAGo.AddComponent<PlantZone>();
            BoxCollider colA = siteAGo.AddComponent<BoxCollider>();
            colA.isTrigger = true;
            colA.size = new Vector3(12f, 4f, 12f);

            GameObject siteBGo = new GameObject("Site_B_Zone");
            siteBGo.transform.position = new Vector3(18f, 0f, 20f);
            PlantZone siteB = siteBGo.AddComponent<PlantZone>();
            BoxCollider colB = siteBGo.AddComponent<BoxCollider>();
            colB.isTrigger = true;
            colB.size = new Vector3(12f, 4f, 12f);

            // 5. Spike Device
            GameObject spikeGo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            spikeGo.name = "Spike_Device";
            spikeGo.transform.localScale = new Vector3(0.5f, 0.4f, 0.5f);
            spikeGo.transform.position = new Vector3(-18f, 0.4f, 20f);
            SpikeController spike = spikeGo.AddComponent<SpikeController>();

            // 6. Round Manager
            GameObject roundMgrGo = new GameObject("RoundManager");
            RoundManager roundManager = roundMgrGo.AddComponent<RoundManager>();

            // 7. Player Rig
            GameObject player = CreatePlayerRig();
            player.transform.position = new Vector3(0f, 1f, -20f);

            // 8. 3 Enemy AI Bots
            CreateAIBot("Bot_Duelist_1", new Vector3(-15f, 1f, 15f), Team.Attackers, BotRole.Duelist);
            CreateAIBot("Bot_Sentinel_2", new Vector3(15f, 1f, 15f), Team.Attackers, BotRole.Sentinel);
            CreateAIBot("Bot_Controller_3", new Vector3(0f, 1f, 22f), Team.Attackers, BotRole.Controller);

            // 9. Save Scene
            EditorSceneManager.SaveScene(scene, SCENE_PATH);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"<color=green>[V-Strike]</color> Successfully built Combat Demo Scene at: {SCENE_PATH}");
        }

        private static GameObject CreateCoverBox(string name, Vector3 pos, Vector3 size)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.position = pos;
            box.transform.localScale = size;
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

            GameObject weaponGo = new GameObject("FPS_Weapon_Viewmodel");
            weaponGo.transform.parent = camGo.transform;
            weaponGo.transform.localPosition = new Vector3(0.38f, -0.32f, 0.65f);
            weaponGo.transform.localEulerAngles = new Vector3(-5.0f, -8.0f, 2.0f);
            WeaponController weapon = weaponGo.AddComponent<WeaponController>();
            FPSWeaponViewmodel viewmodel = weaponGo.AddComponent<FPSWeaponViewmodel>();

            WeaponData pistolData = AssetDatabase.LoadAssetAtPath<WeaponData>("Assets/Data/Weapons/Classic.asset");
            if (pistolData == null)
            {
                pistolData = ScriptableObject.CreateInstance<WeaponData>();
                GameObject pistolPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/PolyOne/Free Gun/Prefabs/FN_Five_Seven.prefab");
                pistolData.Initialize("Classic", WeaponCategory.Sidearm, 0, 0.148f, 78f, 26f, 22f, 12, 36, 1.5f, false, false, pistolPrefab);
            }
            weapon.EquipWeaponData(pistolData);

            SerializedObject pMovSO = new SerializedObject(movement);
            pMovSO.FindProperty("_characterController").objectReferenceValue = cc;
            pMovSO.FindProperty("_inputHandler").objectReferenceValue = input;
            pMovSO.FindProperty("_cameraTransform").objectReferenceValue = camGo.transform;
            pMovSO.ApplyModifiedProperties();

            SerializedObject pInpSO = new SerializedObject(input);
            pInpSO.FindProperty("_fpsCamera").objectReferenceValue = fpsCam;
            pInpSO.FindProperty("_movement").objectReferenceValue = movement;
            pInpSO.ApplyModifiedProperties();

            SerializedObject fpsCamSO = new SerializedObject(fpsCam);
            fpsCamSO.FindProperty("_characterBody").objectReferenceValue = playerGo.transform;
            fpsCamSO.FindProperty("_cameraTransform").objectReferenceValue = camGo.transform;
            fpsCamSO.ApplyModifiedProperties();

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
            nav.speed = 4.5f;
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
