#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using VStrike.Player;
using VStrike.Weapons;
using VStrike.Combat;
using VStrike.Abilities;
using VStrike.Round;
using VStrike.UI;

namespace VStrike.Editor
{
    /// <summary>
    /// Injects or attaches the full Tactical UI/UX HUD directly to whatever scene is currently open in Unity Editor!
    /// Works with any active scene: main, AscentTacticalMap, or custom scene.
    /// </summary>
    [InitializeOnLoad]
    public static class SceneUIInjector
    {
        static SceneUIInjector()
        {
            EditorApplication.delayCall += () =>
            {
                // Auto-inject if canvas is missing in current active scene
                if (Object.FindFirstObjectByType<TacticalHUDController>() == null)
                {
                    Debug.Log("<color=cyan>[V-Strike]</color> Auto-installing Tactical Master HUD into current Scene...");
                    InjectUIToCurrentScene();
                }
            };
        }

        [MenuItem("V-Strike/Inject Tactical UI into Current Scene")]
        public static void InjectUIToCurrentScene()
        {
            // 1. Locate player or create one if missing
            GameObject playerGo = GameObject.Find("Player_Agent");
            if (playerGo == null)
            {
                playerGo = GameObject.FindWithTag("Player");
            }
            if (playerGo == null)
            {
                playerGo = Object.FindFirstObjectByType<PlayerMovement>()?.gameObject;
            }

            if (playerGo == null)
            {
                Debug.LogWarning("<color=yellow>[V-Strike]</color> No Player found in current scene, creating one at origin...");
                playerGo = new GameObject("Player_Agent");
                playerGo.transform.position = new Vector3(0f, 1f, 0f);
            }

            // Ensure player components exist
            Damageable damageable = playerGo.GetComponent<Damageable>() ?? playerGo.AddComponent<Damageable>();
            WeaponController weapon = playerGo.GetComponentInChildren<WeaponController>();
            AbilityManager abilities = playerGo.GetComponent<AbilityManager>() ?? playerGo.AddComponent<AbilityManager>();
            RoundManager roundManager = Object.FindFirstObjectByType<RoundManager>();
            SpikeController spike = Object.FindFirstObjectByType<SpikeController>();

            // Remove existing HUD if already present to avoid duplication
            Transform existingHud = playerGo.transform.Find("Tactical_Master_HUD");
            if (existingHud != null)
            {
                Object.DestroyImmediate(existingHud.gameObject);
            }
            GameObject oldCanvas = GameObject.Find("Tactical_Master_HUD");
            if (oldCanvas != null)
            {
                Object.DestroyImmediate(oldCanvas);
            }

            // 2. Build Canvas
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

            // Textures
            Sprite avatarSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Textures/avatar_agent.jpg");
            Sprite ringSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Textures/avatar_badge_ring.jpg");
            Sprite bannerBgSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Textures/hud_banner_bg.jpg");

            // 1. TOP BAR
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

            // 2. BOTTOM LEFT (Vitals + Avatar)
            GameObject vitalsPanel = CreateUIElement("Vitals_Panel", canvasGo.transform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(170f, 90f), new Vector2(320f, 120f));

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

            GameObject hpTextGo = CreateUIText("Health_Value", vitalsPanel.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -20f), new Vector2(100f, 36f));
            TextMeshProUGUI hpTmp = hpTextGo.GetComponent<TextMeshProUGUI>();
            hpTmp.text = "100";
            hpTmp.fontSize = 32f;
            hpTmp.fontStyle = FontStyles.Bold;
            hpTmp.color = new Color(0.2f, 0.95f, 0.55f);

            Slider hpSlider = CreateSimpleBar("Health_Bar", vitalsPanel.transform, new Vector2(20f, -42f), new Vector2(180f, 12f), new Color(0.18f, 0.85f, 0.45f));

            GameObject armorTextGo = CreateUIText("Armor_Value", vitalsPanel.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -62f), new Vector2(80f, 26f));
            TextMeshProUGUI armorTmp = armorTextGo.GetComponent<TextMeshProUGUI>();
            armorTmp.text = "50";
            armorTmp.fontSize = 20f;
            armorTmp.color = new Color(0.35f, 0.75f, 1.0f);

            Slider armorSlider = CreateSimpleBar("Armor_Bar", vitalsPanel.transform, new Vector2(20f, -76f), new Vector2(180f, 8f), new Color(0.3f, 0.7f, 1f));

            // 3. BOTTOM RIGHT (Weapon & Ammo)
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

            // 4. BOTTOM CENTER (Abilities)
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

            // 5. CENTER CROSSHAIR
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
            if (weapon != null) crosshair.BindWeapon(weapon);

            // 6. HIT MARKER
            GameObject hitMarkerGo = CreateUIElement("HitMarker_UI", canvasGo.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(24f, 24f));
            Image markerImg = hitMarkerGo.AddComponent<Image>();
            markerImg.color = Color.white;
            HitMarkerUI hitMarker = hitMarkerGo.AddComponent<HitMarkerUI>();
            SerializedObject hitSO = new SerializedObject(hitMarker);
            hitSO.FindProperty("_markerImage").objectReferenceValue = markerImg;
            hitSO.ApplyModifiedProperties();

            // 7. INTERACTION / SPIKE PROGRESS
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

            // Mark Scene Dirty so changes are saved
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

            Debug.Log("<color=green>[V-Strike]</color> Successfully injected Master Tactical UI/UX HUD into current scene!");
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
            img.color = new Color(0.2f, 1f, 0.4f, 0.95f);
            img.raycastTarget = false;
            return line.GetComponent<RectTransform>();
        }

        private static Slider CreateSimpleBar(string name, Transform parent, Vector2 anchoredPos, Vector2 size, Color fillColor)
        {
            GameObject barGo = CreateUIElement(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), anchoredPos, size);
            Slider slider = barGo.AddComponent<Slider>();

            GameObject bgGo = CreateUIElement("Background", barGo.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Image bgImg = bgGo.AddComponent<Image>();
            bgImg.color = new Color(0.1f, 0.12f, 0.15f, 0.8f);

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
    }
}
#endif
