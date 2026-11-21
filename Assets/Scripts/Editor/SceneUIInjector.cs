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

                if (Object.FindFirstObjectByType<ValorantHUDController>() == null)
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
            if (playerGo == null) playerGo = Object.FindFirstObjectByType<PlayerMovement>()?.gameObject;

            if (playerGo == null)
            {
                playerGo = new GameObject("Player_Agent");
                playerGo.transform.position = new Vector3(0f, 1f, 0f);
            }

            // Ensure player components exist
            Damageable damageable = playerGo.GetComponent<Damageable>() ?? playerGo.AddComponent<Damageable>();
            WeaponController weapon = playerGo.GetComponentInChildren<WeaponController>();
            AbilityManager abilities = playerGo.GetComponent<AbilityManager>() ?? playerGo.AddComponent<AbilityManager>();
            RoundManager roundManager = Object.FindFirstObjectByType<RoundManager>();
            SpikeController spike = Object.FindFirstObjectByType<SpikeController>();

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

            // Mark Scene Dirty so changes persist
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

            Debug.Log("<color=green>[V-Strike]</color> Successfully injected official 7-Zone Valorant HUD (UIDocument + UXML + USS) into active scene!");
        }
    }
}
#endif
