#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using VStrike.Player;
using VStrike.Weapons;
using VStrike.Combat;
using VStrike.Abilities;
using VStrike.Round;
using VStrike.UI;
using Unity.Cinemachine;

namespace VStrike.Editor
{
    /// <summary>
    /// Injects the official 7-zone VALORANT HUD into the currently active Unity scene:
    /// - 01 Minimap (Top-Left)
    /// - 02 Match Status (Top-Center)
    /// - 03 Kill Feed (Top-Right)
    /// - 04 Player Status (Bottom-Left)
    /// - 05 Ability Bar (Bottom-Center)
    /// - 06 Weapon & Combat HUD (Bottom-Right)
    /// - 07 Crosshair & Damage Direction Indicator (Center)
    /// Built using Unity UI Toolkit (UIDocument + UXML + USS) strictly following valorant_hud_description.json!
    /// </summary>
    [InitializeOnLoad]
    public static class SceneUIInjector
    {
        private const string UXML_PATH = "Assets/UI/ValorantHUD.uxml";

        static SceneUIInjector()
        {
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode) return;

                if (Object.FindAnyObjectByType<ValorantHUDController>() == null)
                {
                    Debug.Log("<color=cyan>[V-Strike]</color> Auto-installing official 7-Zone Valorant HUD into current scene...");
                    InjectUIToCurrentScene();
                }
            };
        }

        [MenuItem("V-Strike/Inject Valorant UI (Official 7-Zones) into Current Scene")]
        public static void InjectUIToCurrentScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("[V-Strike] Please exit Play Mode before injecting UI.");
                return;
            }
            // 1. Locate player or create one
            GameObject playerGo = GameObject.Find("Player_Agent");
            if (playerGo == null) playerGo = GameObject.FindWithTag("Player");
            if (playerGo == null) playerGo = Object.FindAnyObjectByType<PlayerMovement>()?.gameObject;

            if (playerGo == null)
            {
                playerGo = new GameObject("Player_Agent");
                playerGo.transform.position = new Vector3(0f, 1f, 0f);
            }

            // Ensure player components exist
            Damageable damageable = playerGo.GetComponent<Damageable>() ?? playerGo.AddComponent<Damageable>();
            WeaponController weapon = playerGo.GetComponentInChildren<WeaponController>();
            AbilityManager abilities = playerGo.GetComponent<AbilityManager>() ?? playerGo.AddComponent<AbilityManager>();
            RoundManager roundManager = Object.FindAnyObjectByType<RoundManager>();
            SpikeController spike = Object.FindAnyObjectByType<SpikeController>();

            // Remove legacy canvas if present to prevent duplication
            Transform legacyHud = playerGo.transform.Find("Tactical_Master_HUD");
            if (legacyHud != null) Object.DestroyImmediate(legacyHud.gameObject);
            GameObject oldCanvas = GameObject.Find("Tactical_Master_HUD");
            if (oldCanvas != null) Object.DestroyImmediate(oldCanvas);

            // 2. Setup or retrieve UIDocument on Player
            UIDocument uiDoc = playerGo.GetComponent<UIDocument>();
            if (uiDoc == null)
            {
                uiDoc = playerGo.AddComponent<UIDocument>();
            }

            // Load and assign UXML Asset & PanelSettings
            VisualTreeAsset uxmlAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UXML_PATH);
            if (uxmlAsset != null)
            {
                uiDoc.visualTreeAsset = uxmlAsset;
            }
            else
            {
                Debug.LogError($"<color=red>[V-Strike]</color> Could not find UXML asset at {UXML_PATH}!");
            }

            PanelSettings panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/UI Toolkit/PanelSettings.asset");
            if (panelSettings == null)
            {
                string[] pGuids = AssetDatabase.FindAssets("t:PanelSettings");
                if (pGuids.Length > 0)
                {
                    panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(AssetDatabase.GUIDToAssetPath(pGuids[0]));
                }
            }
            if (panelSettings != null)
            {
                uiDoc.panelSettings = panelSettings;
            }

            // 3. Setup ValorantHUDController
            ValorantHUDController hudController = playerGo.GetComponent<ValorantHUDController>();
            if (hudController == null)
            {
                hudController = playerGo.AddComponent<ValorantHUDController>();
            }

            hudController.BindPlayer(damageable, weapon, abilities, roundManager, spike);

            // 4. Attach Cinemachine to Camera
            Camera cam = playerGo.GetComponentInChildren<Camera>();
            if (cam != null)
            {
                if (cam.GetComponent<CinemachineBrain>() == null)
                {
                    cam.gameObject.AddComponent<CinemachineBrain>();
                }

                Transform existingVcam = cam.transform.Find("CM_FPS_VirtualCamera");
                if (existingVcam == null)
                {
                    GameObject vcamGo = new GameObject("CM_FPS_VirtualCamera");
                    vcamGo.transform.parent = cam.transform;
                    vcamGo.transform.localPosition = Vector3.zero;
                    CinemachineCamera cmCam = vcamGo.AddComponent<CinemachineCamera>();
                    cmCam.Priority = 10;
                }
            }

            // 5. Attach Default Capsule Model to Player if missing
            Transform existingCapsule = playerGo.transform.Find("Player_Capsule_Model");
            if (existingCapsule == null)
            {
                const string BODY_PREFAB_PATH = "Assets/AssetHunts!/GameDev Essential Kit - Capsule/Asset/Capsule Full Body/Body_AA_01.prefab";
                const string EYE_PREFAB_PATH = "Assets/AssetHunts!/GameDev Essential Kit - Capsule/Asset/Capsule Eye/Eyes_Basic_Male_01.prefab";

                GameObject bodyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(BODY_PREFAB_PATH);
                if (bodyPrefab != null)
                {
                    GameObject visual = Object.Instantiate(bodyPrefab, playerGo.transform);
                    visual.name = "Player_Capsule_Model";
                    visual.transform.localPosition = Vector3.zero;
                    visual.transform.localRotation = Quaternion.identity;

                    GameObject eyePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(EYE_PREFAB_PATH);
                    if (eyePrefab != null)
                    {
                        GameObject eyes = Object.Instantiate(eyePrefab, visual.transform);
                        eyes.name = "Capsule_Eyes";
                        eyes.transform.localPosition = new Vector3(0f, 1.25f, 0.45f);
                        eyes.transform.localRotation = Quaternion.identity;
                    }
                }
            }

            // Mark Scene Dirty so changes persist
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

            Debug.Log("<color=green>[V-Strike]</color> Successfully injected official 7-Zone Valorant HUD + Cinemachine + Default Capsule into active scene!");
        }
    }
}
#endif
