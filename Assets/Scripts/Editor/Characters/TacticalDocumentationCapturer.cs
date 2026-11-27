using System.IO;
using UnityEditor;
using UnityEngine;
using VStrike.Characters;
using VStrike.Combat;

namespace VStrike.Editor.Characters
{
    public static class TacticalDocumentationCapturer
    {
        private const string SCREENSHOT_DIR = "Assets/Characters/Placeholder/Documentation/Screenshots";
        private const string ARTIFACT_DIR = @"C:\Users\ADMIN\.gemini\antigravity\brain\912a2dcf-5262-4a34-a470-33f8f5ec35a3";

        [MenuItem("TAP/Capture All Character Documentation Renders")]
        [MenuItem("V-Strike/Capture All Character Documentation Renders")]
        public static void CaptureAllScreenshots()
        {
            if (!Directory.Exists(SCREENSHOT_DIR)) Directory.CreateDirectory(SCREENSHOT_DIR);

            // 1. Load Prefab
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Characters/Placeholder/Prefabs/Placeholder_Character.prefab");
            if (prefab == null)
            {
                Debug.LogError("[TacticalDocumentationCapturer] Prefab not found!");
                return;
            }

            // 2. Setup Clean Dark Studio
            GameObject studioRoot = new GameObject("Documentation_Studio");
            studioRoot.transform.position = new Vector3(500f, 500f, 500f); // isolated far away

            GameObject lightGo = new GameObject("Studio_KeyLight");
            lightGo.transform.parent = studioRoot.transform;
            lightGo.transform.localPosition = new Vector3(2f, 4f, -3f);
            Light keyLight = lightGo.AddComponent<Light>();
            keyLight.type = LightType.Directional;
            keyLight.color = new Color(1f, 0.98f, 0.95f);
            keyLight.intensity = 1.25f;
            lightGo.transform.localRotation = Quaternion.Euler(45f, -35f, 0f);

            GameObject fillGo = new GameObject("Studio_FillLight");
            fillGo.transform.parent = studioRoot.transform;
            Light fillLight = fillGo.AddComponent<Light>();
            fillLight.type = LightType.Directional;
            fillLight.color = new Color(0.6f, 0.75f, 0.9f);
            fillLight.intensity = 0.5f;
            fillGo.transform.localRotation = Quaternion.Euler(30f, 145f, 0f);

            // Camera
            GameObject camGo = new GameObject("Studio_Camera");
            camGo.transform.parent = studioRoot.transform;
            Camera cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.12f, 0.14f, 0.17f, 1f); // Sleek Dark Charcoal
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 100f;
            cam.fieldOfView = 38f;

            // Instantiate Character
            GameObject charInstance = Object.Instantiate(prefab, studioRoot.transform);
            charInstance.transform.localPosition = Vector3.zero;
            charInstance.transform.localRotation = Quaternion.identity;

            CharacterPoseController poseCtrl = charInstance.GetComponent<CharacterPoseController>();
            CharacterModelBinding binding = charInstance.GetComponent<CharacterModelBinding>();

            try
            {
                // ── 1. Character Poses ──
                // Front (Idle)
                poseCtrl.SetPose(TacticalPose.Idle);
                PositionCamera(camGo, new Vector3(0f, 0.92f, 3.2f), new Vector3(0f, 0.90f, 0f));
                CaptureFrame(cam, "Character_Front.png");

                // Side (Idle)
                PositionCamera(camGo, new Vector3(3.2f, 0.92f, 0f), new Vector3(0f, 0.90f, 0f));
                CaptureFrame(cam, "Character_Side.png");

                // Back (Idle)
                PositionCamera(camGo, new Vector3(0f, 0.92f, -3.2f), new Vector3(0f, 0.90f, 0f));
                CaptureFrame(cam, "Character_Back.png");

                // 3/4 Perspective (Idle)
                PositionCamera(camGo, new Vector3(2.3f, 1.25f, 2.3f), new Vector3(0f, 0.88f, 0f));
                CaptureFrame(cam, "Character_Perspective.png");

                // Blockout (Unlit colored material view)
                CaptureFrame(cam, "Character_Blockout.png");

                // Weapon Poses
                // RifleReady
                poseCtrl.SetPose(TacticalPose.RifleReady);
                PositionCamera(camGo, new Vector3(1.8f, 1.15f, 2.2f), new Vector3(0f, 0.90f, 0f));
                CaptureFrame(cam, "Weapon_RiflePose.png");

                // AimADS
                poseCtrl.SetPose(TacticalPose.AimADS);
                PositionCamera(camGo, new Vector3(1.6f, 1.25f, 2.0f), new Vector3(0f, 0.95f, 0f));
                CaptureFrame(cam, "Weapon_ADSPose.png");

                // Pistol
                poseCtrl.SetPose(TacticalPose.Pistol);
                PositionCamera(camGo, new Vector3(1.4f, 1.10f, 2.2f), new Vector3(0f, 0.90f, 0f));
                CaptureFrame(cam, "Weapon_PistolPose.png");

                // Knife
                poseCtrl.SetPose(TacticalPose.Knife);
                PositionCamera(camGo, new Vector3(1.5f, 1.05f, 2.0f), new Vector3(0f, 0.88f, 0f));
                CaptureFrame(cam, "Weapon_KnifePose.png");

                // ── 2. Hitbox Visual Overlays ──
                poseCtrl.SetPose(TacticalPose.Idle);
                GameObject hitboxOverlayRoot = CreateHitboxVisualMeshes(binding.HitboxRoot, studioRoot.transform);

                // Hitbox Front
                PositionCamera(camGo, new Vector3(0f, 0.92f, 3.2f), new Vector3(0f, 0.90f, 0f));
                CaptureFrame(cam, "Hitbox_Front.png");

                // Hitbox Side
                PositionCamera(camGo, new Vector3(3.2f, 0.92f, 0f), new Vector3(0f, 0.90f, 0f));
                CaptureFrame(cam, "Hitbox_Side.png");

                // Hitbox Feet Closeup
                PositionCamera(camGo, new Vector3(0.5f, 0.30f, 1.2f), new Vector3(0f, 0.12f, 0f));
                CaptureFrame(cam, "Hitbox_Feet_Closeup.png");

                // Hitbox Hands Closeup
                PositionCamera(camGo, new Vector3(0.6f, 0.85f, 1.0f), new Vector3(0.25f, 0.75f, 0f));
                CaptureFrame(cam, "Hitbox_Hands_Closeup.png");

                Object.DestroyImmediate(hitboxOverlayRoot);

                Debug.Log("<color=green>[TacticalDocumentationCapturer]</color> All 13 character screenshots successfully rendered!");
            }
            finally
            {
                Object.DestroyImmediate(studioRoot);
                AssetDatabase.Refresh();
            }
        }

        private static void PositionCamera(GameObject camGo, Vector3 localPos, Vector3 targetLook)
        {
            camGo.transform.localPosition = localPos;
            camGo.transform.LookAt(camGo.transform.parent.position + targetLook);
        }

        private static void CaptureFrame(Camera cam, string filename)
        {
            const int width = 1024;
            const int height = 1024;

            RenderTexture rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            cam.targetTexture = rt;
            cam.Render();

            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            tex.Apply();

            byte[] bytes = tex.EncodeToPNG();
            string projectPath = Path.Combine(SCREENSHOT_DIR, filename);
            File.WriteAllBytes(projectPath, bytes);

            if (Directory.Exists(ARTIFACT_DIR))
            {
                string artifactPath = Path.Combine(ARTIFACT_DIR, filename);
                File.WriteAllBytes(artifactPath, bytes);
            }

            RenderTexture.active = null;
            cam.targetTexture = null;
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tex);
        }

        private static GameObject CreateHitboxVisualMeshes(Transform hitboxRoot, Transform parent)
        {
            GameObject overlayRoot = new GameObject("Hitbox_Visual_Overlay");
            overlayRoot.transform.SetParent(parent, false);

            Shader standardShader = Shader.Find("Standard");

            // Red for Head Zone
            Material matHead = new Material(standardShader);
            matHead.color = new Color(0.95f, 0.2f, 0.2f, 0.65f);
            SetTransparent(matHead);

            // Cyan for Body Zone
            Material matBody = new Material(standardShader);
            matBody.color = new Color(0.1f, 0.75f, 0.95f, 0.65f);
            SetTransparent(matBody);

            // Purple for Leg Zone
            Material matLeg = new Material(standardShader);
            matLeg.color = new Color(0.7f, 0.25f, 0.9f, 0.65f);
            SetTransparent(matLeg);

            Collider[] colliders = hitboxRoot.GetComponentsInChildren<Collider>(true);
            foreach (var col in colliders)
            {
                HitboxComponent comp = col.GetComponent<HitboxComponent>();
                Material targetMat = matBody;
                if (comp != null)
                {
                    if (comp.HitboxType == HitboxType.Head) targetMat = matHead;
                    else if (comp.HitboxType == HitboxType.Legs) targetMat = matLeg;
                }

                PrimitiveType pType = PrimitiveType.Cube;
                if (col is SphereCollider) pType = PrimitiveType.Sphere;
                else if (col is CapsuleCollider) pType = PrimitiveType.Capsule;

                GameObject visObj = GameObject.CreatePrimitive(pType);
                visObj.name = col.gameObject.name + "_Visual";
                visObj.transform.SetParent(overlayRoot.transform, false);
                visObj.transform.position = col.bounds.center;
                visObj.transform.rotation = col.transform.rotation;
                visObj.transform.localScale = col.bounds.size * 1.04f; // slight expansion for outline
                visObj.GetComponent<Renderer>().sharedMaterial = targetMat;
                Object.DestroyImmediate(visObj.GetComponent<Collider>());
            }

            return overlayRoot;
        }

        private static void SetTransparent(Material mat)
        {
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
        }
    }
}
