using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using VStrike.UI;

namespace VStrike.Editor
{
    public static class MainMenuSetupAndCapture
    {
        private const string SCENE_PATH = "Assets/Scenes/MainMenu.unity";
        private const string UXML_PATH = "Assets/UI/MainMenu.uxml";
        private const string PANEL_SETTINGS_PATH = "Assets/UI Toolkit/PanelSettings.asset";
        private const string VALIDATION_DIR = "Builds/UI_Validation";
        private const string ARTIFACT_DIR = @"C:\Users\ADMIN\.gemini\antigravity\brain\5e5af562-0c82-46e5-b54c-744dd3364d10";

        [MenuItem("V-Strike/Build Standalone Player")]
        public static void BuildStandalonePlayer()
        {
            BuildPlayerOptions options = new BuildPlayerOptions();
            options.scenes = new[] { "Assets/Scenes/MainMenu.unity", "Assets/Scenes/AscentTacticalMap.unity" };
            options.locationPathName = "Builds/Win64/VStrike.exe";
            options.target = BuildTarget.StandaloneWindows64;
            options.options = BuildOptions.None;

            var report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"[Build] Result: {report.summary.result}, Total Time: {report.summary.totalTime.TotalSeconds}s, Total Size: {report.summary.totalSize} bytes");
        }

        [MenuItem("V-Strike/Setup and Capture Main Menu")]
        public static void RunSetupAndCapture()
        {
            Debug.Log("[MainMenuSetupAndCapture] Starting Main Menu setup and validation...");

            if (!Directory.Exists(VALIDATION_DIR)) Directory.CreateDirectory(VALIDATION_DIR);
            if (!Directory.Exists(ARTIFACT_DIR)) Directory.CreateDirectory(ARTIFACT_DIR);

            // 1. Create or Open MainMenu Scene
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 2. Setup Camera
            GameObject camGo = new GameObject("Main Camera");
            Camera cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.043f, 0.067f, 0.094f, 1f); // #0B1118
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 100f;
            camGo.tag = "MainCamera";

            // 3. Load Assets
            VisualTreeAsset uxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UXML_PATH);
            PanelSettings panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(PANEL_SETTINGS_PATH);

            if (uxml == null)
            {
                Debug.LogError($"[MainMenuSetupAndCapture] Failed to load UXML at {UXML_PATH}");
                return;
            }

            if (panelSettings == null)
            {
                Debug.LogError($"[MainMenuSetupAndCapture] Failed to load PanelSettings at {PANEL_SETTINGS_PATH}");
                return;
            }

            // 4. Create UI Document GameObject
            GameObject uiGo = new GameObject("MainMenu_UIDocument");
            UIDocument uiDoc = uiGo.AddComponent<UIDocument>();
            uiDoc.visualTreeAsset = uxml;
            uiDoc.panelSettings = panelSettings;

            MainMenuController controller = uiGo.AddComponent<MainMenuController>();

            // 5. Save Scene
            EditorSceneManager.SaveScene(scene, SCENE_PATH);
            Debug.Log($"[MainMenuSetupAndCapture] Saved MainMenu scene at {SCENE_PATH}");

            // 6. Update EditorBuildSettings to include MainMenu as Scene 0
            UpdateBuildSettings(SCENE_PATH);

            // 7. Validate UI Hierarchy Elements
            controller.InitializeUI();
            VisualElement root = uiDoc.rootVisualElement;
            ValidateVisualTreeHierarchy(root, controller);

            // 8. Capture Across 5 Target Resolutions
            CaptureAllResolutions(cam, uiDoc, panelSettings);

            AssetDatabase.Refresh();
            Debug.Log("<color=green>[MainMenuSetupAndCapture] COMPLETED SUCCESSFULLY!</color>");
        }

        private static void UpdateBuildSettings(string scenePath)
        {
            var scenes = EditorBuildSettings.scenes;
            bool exists = false;
            foreach (var s in scenes)
            {
                if (s.path == scenePath) { exists = true; break; }
            }

            if (!exists)
            {
                var newScenes = new EditorBuildSettingsScene[scenes.Length + 1];
                newScenes[0] = new EditorBuildSettingsScene(scenePath, true);
                for (int i = 0; i < scenes.Length; i++)
                {
                    newScenes[i + 1] = scenes[i];
                }
                EditorBuildSettings.scenes = newScenes;
                Debug.Log($"[MainMenuSetupAndCapture] Added {scenePath} as scene 0 in EditorBuildSettings.");
            }
        }

        private static void ValidateVisualTreeHierarchy(VisualElement root, MainMenuController controller)
        {
            if (root == null)
            {
                Debug.LogError("[Validation] Root VisualElement is null!");
                return;
            }

            string[] requiredElements = {
                "top-navigation",
                "nav-left-group",
                "btn-nav-play",
                "left-mode-panel",
                "mode-banner-card",
                "btn-practice-range",
                "btn-party-code",
                "btn-party-privacy",
                "btn-leave-party",
                "center-party-area",
                "party-slots-row",
                "party-slot-1",
                "party-slot-2",
                "player-card-center",
                "party-slot-4",
                "party-slot-5",
                "matchmaking-container",
                "btn-find-match",
                "right-news-panel",
                "card-news-featured",
                "card-news-challenge",
                "card-news-vct",
                "card-news-patch",
                "social-toolbar",
                "friends-list"
            };

            int passed = 0;
            foreach (var id in requiredElements)
            {
                var elem = root.Q(id);
                if (elem != null)
                {
                    passed++;
                }
                else
                {
                    Debug.LogWarning($"[Validation Warning] Element '{id}' not found in VisualTree!");
                }
            }

            Debug.Log($"[Validation] VisualTree elements checked: {passed}/{requiredElements.Length} passed.");

            // Test Controller interaction
            controller.StartMatchmaking();
            if (controller.IsSearchingMatch)
            {
                Debug.Log("[Validation] Matchmaking Start State: PASSED");
            }
            controller.CancelMatchmaking();
            if (!controller.IsSearchingMatch)
            {
                Debug.Log("[Validation] Matchmaking Cancel State: PASSED");
            }

            controller.AddTeammateToParty();
            if (controller.PartyCount == 2)
            {
                Debug.Log("[Validation] Party Teammate Addition State: PASSED");
            }
            controller.ResetPartyToSolo();
            if (controller.PartyCount == 1)
            {
                Debug.Log("[Validation] Party Reset To Solo State: PASSED");
            }
        }

        private static void CaptureAllResolutions(Camera cam, UIDocument uiDoc, PanelSettings baseSettings)
        {
            (int width, int height, string label)[] resolutions = {
                (1280, 720, "1280x720"),
                (1366, 768, "1366x768"),
                (1600, 900, "1600x900"),
                (1920, 1080, "1920x1080"),
                (2560, 1440, "2560x1440")
            };

            foreach (var res in resolutions)
            {
                CaptureResolution(cam, uiDoc, baseSettings, res.width, res.height, res.label);
            }
        }

        private static void CaptureResolution(Camera cam, UIDocument uiDoc, PanelSettings baseSettings, int width, int height, string label)
        {
            RenderTexture rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 1;
            rt.Create();

            // Set render mode & target
            PanelSettings prevSettings = uiDoc.panelSettings;
            
            // Create runtime clone of panelSettings for this resolution
            PanelSettings resSettings = ScriptableObject.Instantiate(baseSettings);
            resSettings.match = 0.5f;
            resSettings.referenceResolution = new Vector2Int(1920, 1080);
            resSettings.scaleMode = PanelScaleMode.ScaleWithScreenSize;

            uiDoc.panelSettings = resSettings;
            uiDoc.enabled = false;
            uiDoc.enabled = true;

            // Render camera & UI
            cam.targetTexture = rt;
            cam.Render();

            // Read pixels
            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            tex.Apply();

            byte[] pngData = tex.EncodeToPNG();

            string localFile = Path.Combine(VALIDATION_DIR, $"MainMenu_{label}.png");
            File.WriteAllBytes(localFile, pngData);
            Debug.Log($"[Capture] Saved resolution capture: {localFile} ({pngData.Length} bytes)");

            string artifactFile = Path.Combine(ARTIFACT_DIR, $"MainMenu_{label}.png");
            File.WriteAllBytes(artifactFile, pngData);

            // Cleanup
            RenderTexture.active = null;
            cam.targetTexture = null;
            uiDoc.panelSettings = prevSettings;

            Object.DestroyImmediate(resSettings);
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tex);
        }
    }
}
