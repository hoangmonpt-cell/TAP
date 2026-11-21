using UnityEngine;
using VStrike.Player;

namespace VStrike.Weapons
{
    /// <summary>
    /// Controls the First-Person 3D Weapon Viewmodel placement, alignment, weapon sway, walk bob,
    /// and firing kick according to tactical FPS / Valorant specifications:
    /// - Resting position in lower-right quadrant: localPos ~(0.38, -0.32, 0.65), localRot ~(-5.0, -8.0, 2.0)
    /// - Muzzle points upward and slightly inward toward screen center (~65%, 59%), leaving (50%, 50%) crosshair clear.
    /// - Procedural weapon sway driven by mouse delta.
    /// - Procedural breathing & movement bob driven by player locomotion.
    /// - Procedural recoil impulse & smooth recovery on shot.
    /// - Equip raise animation on weapon switch.
    /// </summary>
    public class FPSWeaponViewmodel : MonoBehaviour
    {
        [Header("Valorant Reference Transform Starter")]
        [Tooltip("Base local position relative to FPS Weapon Camera (Valorant ref: x=0.245, y=-0.145, z=0.55)")]
        [SerializeField] private Vector3 _defaultLocalPosition = new Vector3(0.245f, -0.145f, 0.55f);
        
        [Tooltip("Base local euler angles (Valorant ref: x=-3.5, y=-6.5, z=1.0)")]
        [SerializeField] private Vector3 _defaultLocalEuler = new Vector3(-3.5f, -6.5f, 1.0f);

        [Header("Model Scale")]
        [SerializeField] private Vector3 _viewmodelScale = new Vector3(1f, 1f, 1f);

        [Header("Procedural Sway Settings")]
        [SerializeField] private float _swayAmount = 0.02f;
        [SerializeField] private float _maxSwayDistance = 0.06f;
        [SerializeField] private float _swaySmoothness = 8f;
        [SerializeField] private float _swayRotationMultiplier = 2.5f;

        [Header("Procedural Bob Settings")]
        [SerializeField] private float _bobFrequencyIdle = 1.2f;
        [SerializeField] private float _bobAmountIdle = 0.002f;
        [SerializeField] private float _bobFrequencyWalk = 7.5f;
        [SerializeField] private float _bobAmountWalk = 0.015f;
        [SerializeField] private float _bobSmoothness = 10f;

        [Header("Procedural Recoil Kick Settings")]
        [SerializeField] private Vector3 _recoilKickBack = new Vector3(-0.01f, 0.015f, -0.05f);
        [SerializeField] private Vector3 _recoilKickRotation = new Vector3(-8f, 2f, -1.5f);
        [SerializeField] private float _recoilSnapiness = 20f;
        [SerializeField] private float _recoilRecoverySpeed = 12f;

        [Header("Equip Animation Settings")]
        [SerializeField] private float _equipDuration = 0.35f;
        [SerializeField] private Vector3 _equipOffset = new Vector3(0f, -0.4f, -0.1f);

        [Header("Optional Viewmodel Rig / Hands")]
        [SerializeField] private Transform _handsRigRoot;
        [SerializeField] private Transform _weaponHolder;

        [Header("References")]
        [SerializeField] private WeaponController _weaponController;
        [SerializeField] private PlayerMovement _playerMovement;
        [SerializeField] private PlayerInputHandler _inputHandler;

        // Runtime dynamic vectors
        private Vector3 _currentSwayPos;
        private Quaternion _currentSwayRot;
        private Vector3 _currentBobPos;
        private Vector3 _currentRecoilPos;
        private Vector3 _targetRecoilPos;
        private Vector3 _currentRecoilRot;
        private Vector3 _targetRecoilRot;

        private float _bobTimer = 0f;
        private float _equipTimer = 1f;
        private bool _isEquipping = false;

        public Vector3 DefaultLocalPosition
        {
            get => _defaultLocalPosition;
            set => _defaultLocalPosition = value;
        }

        public Vector3 DefaultLocalEuler
        {
            get => _defaultLocalEuler;
            set => _defaultLocalEuler = value;
        }

        public Transform WeaponHolder => _weaponHolder != null ? _weaponHolder : transform;

        private void Awake()
        {
            if (_weaponController == null) _weaponController = GetComponentInParent<WeaponController>();
            if (_playerMovement == null) _playerMovement = GetComponentInParent<PlayerMovement>();
            if (_inputHandler == null) _inputHandler = GetComponentInParent<PlayerInputHandler>();

            if (_weaponHolder == null)
            {
                _weaponHolder = transform;
            }

            transform.localScale = _viewmodelScale;

            if (_handsRigRoot == null)
            {
                Transform existing = transform.Find("FPS_Hands_Rig");
                if (existing != null)
                {
                    _handsRigRoot = existing;
                }
                else
                {
                    BuildProceduralHandsRig();
                }
            }
        }

        /// <summary>
        /// Generates procedural first-person arms and gloves extending from the lower-right edge
        /// according to tactical FPS / Valorant specifications.
        /// </summary>
        public void BuildProceduralHandsRig()
        {
            if (_handsRigRoot != null) return;

            Transform existing = transform.Find("FPS_Hands_Rig");
            if (existing != null)
            {
                _handsRigRoot = existing;
                return;
            }

            GameObject handsRoot = new GameObject("FPS_Hands_Rig");
            handsRoot.transform.parent = transform;
            handsRoot.transform.localPosition = Vector3.zero;
            handsRoot.transform.localRotation = Quaternion.identity;
            handsRoot.transform.localScale = Vector3.one;
            _handsRigRoot = handsRoot.transform;

            Shader litShader = Shader.Find("Universal Render Pipeline/Lit");
            if (litShader == null || UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline == null)
            {
                litShader = Shader.Find("Standard") ?? Shader.Find("Diffuse");
            }

            // Sleeve material: Agent white/ice combat suit (#E6ECF5)
            Material sleeveMat = new Material(litShader);
            sleeveMat.color = new Color(0.85f, 0.88f, 0.92f);

            // Glove material: Matte charcoal leather (#18181A)
            Material gloveMat = new Material(litShader);
            gloveMat.color = new Color(0.12f, 0.12f, 0.13f);

            // Armor plate material: Bronze/Gold vambrace (#C59B58)
            Material armorMat = new Material(litShader);
            armorMat.color = new Color(0.75f, 0.58f, 0.32f);

            // 1. Right Forearm entering from bottom-right screen edge
            GameObject rForearm = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            rForearm.name = "Right_Forearm";
            rForearm.transform.parent = _handsRigRoot;
            rForearm.transform.localPosition = new Vector3(0.08f, -0.16f, -0.14f);
            rForearm.transform.localEulerAngles = new Vector3(42f, -16f, 10f);
            rForearm.transform.localScale = new Vector3(0.085f, 0.24f, 0.085f);
            rForearm.GetComponent<Renderer>().sharedMaterial = sleeveMat;
            Collider rCol = rForearm.GetComponent<Collider>();
            if (rCol != null) { if (Application.isPlaying) Destroy(rCol); else DestroyImmediate(rCol); }

            // Right Vambrace (Bronze Armor Plate on top of forearm)
            GameObject rPlate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rPlate.name = "Right_Vambrace";
            rPlate.transform.parent = rForearm.transform;
            rPlate.transform.localPosition = new Vector3(0f, 0.1f, 0.45f);
            rPlate.transform.localEulerAngles = Vector3.zero;
            rPlate.transform.localScale = new Vector3(0.85f, 0.5f, 0.25f);
            rPlate.GetComponent<Renderer>().sharedMaterial = armorMat;
            Collider rpCol = rPlate.GetComponent<Collider>();
            if (rpCol != null) { if (Application.isPlaying) Destroy(rpCol); else DestroyImmediate(rpCol); }

            // 2. Right Glove gripping pistol handle
            GameObject rHand = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rHand.name = "Right_Glove";
            rHand.transform.parent = _handsRigRoot;
            rHand.transform.localPosition = new Vector3(0.02f, -0.05f, -0.07f);
            rHand.transform.localEulerAngles = new Vector3(20f, -5f, 0f);
            rHand.transform.localScale = new Vector3(0.055f, 0.075f, 0.06f);
            rHand.GetComponent<Renderer>().sharedMaterial = gloveMat;
            Collider rhCol = rHand.GetComponent<Collider>();
            if (rhCol != null) { if (Application.isPlaying) Destroy(rhCol); else DestroyImmediate(rhCol); }

            // 3. Left Forearm entering from bottom edge
            GameObject lForearm = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            lForearm.name = "Left_Forearm";
            lForearm.transform.parent = _handsRigRoot;
            lForearm.transform.localPosition = new Vector3(-0.02f, -0.18f, -0.12f);
            lForearm.transform.localEulerAngles = new Vector3(38f, 12f, -10f);
            lForearm.transform.localScale = new Vector3(0.08f, 0.22f, 0.08f);
            lForearm.GetComponent<Renderer>().sharedMaterial = sleeveMat;
            Collider lCol = lForearm.GetComponent<Collider>();
            if (lCol != null) { if (Application.isPlaying) Destroy(lCol); else DestroyImmediate(lCol); }

            // 4. Left Glove cradling base of right hand
            GameObject lHand = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            lHand.name = "Left_Glove";
            lHand.transform.parent = _handsRigRoot;
            lHand.transform.localPosition = new Vector3(-0.015f, -0.065f, -0.075f);
            lHand.transform.localEulerAngles = new Vector3(15f, 15f, 0f);
            lHand.transform.localScale = new Vector3(0.05f, 0.07f, 0.055f);
            lHand.GetComponent<Renderer>().sharedMaterial = gloveMat;
            Collider lhCol = lHand.GetComponent<Collider>();
            if (lhCol != null) { if (Application.isPlaying) Destroy(lhCol); else DestroyImmediate(lhCol); }

            SetLayerRecursively(handsRoot, gameObject.layer);
        }

        private static void SetLayerRecursively(GameObject obj, int layer)
        {
            if (obj == null) return;
            obj.layer = layer;
            foreach (Transform child in obj.transform)
            {
                SetLayerRecursively(child.gameObject, layer);
            }
        }

        private void OnEnable()
        {
            if (_weaponController != null)
            {
                _weaponController.OnFired += HandleFired;
            }
            PlayEquipAnimation();
        }

        private void OnDisable()
        {
            if (_weaponController != null)
            {
                _weaponController.OnFired -= HandleFired;
            }
        }

        private void Update()
        {
            UpdateEquip();
            UpdateSway();
            UpdateBob();
            UpdateRecoil();

            ApplyTransform();
        }

        public void PlayEquipAnimation()
        {
            _equipTimer = 0f;
            _isEquipping = true;
        }

        private void UpdateEquip()
        {
            if (!_isEquipping) return;

            _equipTimer += Time.deltaTime;
            if (_equipTimer >= _equipDuration)
            {
                _equipTimer = _equipDuration;
                _isEquipping = false;
            }
        }

        private void UpdateSway()
        {
            Vector2 mouseDelta = Vector2.zero;
            if (_inputHandler != null)
            {
                mouseDelta = _inputHandler.LookInput;
            }
            else
            {
                mouseDelta = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));
            }

            float moveX = Mathf.Clamp(-mouseDelta.x * _swayAmount, -_maxSwayDistance, _maxSwayDistance);
            float moveY = Mathf.Clamp(-mouseDelta.y * _swayAmount, -_maxSwayDistance, _maxSwayDistance);
            Vector3 targetSwayPos = new Vector3(moveX, moveY, 0f);

            _currentSwayPos = Vector3.Lerp(_currentSwayPos, targetSwayPos, Time.deltaTime * _swaySmoothness);

            Quaternion targetSwayRot = Quaternion.Euler(
                -moveY * _swayRotationMultiplier * 10f,
                moveX * _swayRotationMultiplier * 10f,
                -moveX * _swayRotationMultiplier * 8f
            );
            _currentSwayRot = Quaternion.Slerp(_currentSwayRot, targetSwayRot, Time.deltaTime * _swaySmoothness);
        }

        private void UpdateBob()
        {
            bool isMoving = false;
            float speed = 0f;

            if (_playerMovement != null)
            {
                speed = _playerMovement.Velocity.magnitude;
                isMoving = speed > 0.1f && _playerMovement.CurrentVelocityState != VelocityState.Airborne;
            }

            float freq = isMoving ? _bobFrequencyWalk : _bobFrequencyIdle;
            float amount = isMoving ? _bobAmountWalk : _bobAmountIdle;

            _bobTimer += Time.deltaTime * freq;

            // Figure-eight Lissajous curve for natural weapon movement
            float bobX = Mathf.Sin(_bobTimer) * amount;
            float bobY = (Mathf.Cos(_bobTimer * 2f) - 1f) * (amount * 0.5f);

            Vector3 targetBobPos = new Vector3(bobX, bobY, 0f);
            _currentBobPos = Vector3.Lerp(_currentBobPos, targetBobPos, Time.deltaTime * _bobSmoothness);
        }

        private void HandleFired()
        {
            // Apply impulse to target recoil
            _targetRecoilPos += _recoilKickBack;
            _targetRecoilRot += _recoilKickRotation;
        }

        private void UpdateRecoil()
        {
            // Recover target toward zero
            _targetRecoilPos = Vector3.Lerp(_targetRecoilPos, Vector3.zero, Time.deltaTime * _recoilRecoverySpeed);
            _targetRecoilRot = Vector3.Lerp(_targetRecoilRot, Vector3.zero, Time.deltaTime * _recoilRecoverySpeed);

            // Snappy interpolation toward target
            _currentRecoilPos = Vector3.Lerp(_currentRecoilPos, _targetRecoilPos, Time.deltaTime * _recoilSnapiness);
            _currentRecoilRot = Vector3.Lerp(_currentRecoilRot, _targetRecoilRot, Time.deltaTime * _recoilSnapiness);
        }

        private void ApplyTransform()
        {
            // Calculate equip offset (smooth ease-out raise)
            Vector3 currentEquipOffset = Vector3.zero;
            if (_isEquipping && _equipDuration > 0f)
            {
                float t = _equipTimer / _equipDuration;
                t = Mathf.Sin(t * Mathf.PI * 0.5f); // Ease-out
                currentEquipOffset = Vector3.Lerp(_equipOffset, Vector3.zero, t);
            }

            // Total composite local position
            Vector3 finalLocalPosition = _defaultLocalPosition
                                         + _currentSwayPos
                                         + _currentBobPos
                                         + _currentRecoilPos
                                         + currentEquipOffset;

            // Total composite local rotation
            Quaternion baseRotation = Quaternion.Euler(_defaultLocalEuler);
            Quaternion recoilRotation = Quaternion.Euler(_currentRecoilRot);
            Quaternion finalLocalRotation = baseRotation * _currentSwayRot * recoilRotation;

            transform.localPosition = finalLocalPosition;
            transform.localRotation = finalLocalRotation;
        }

        /// <summary>
        /// Instantiates or equips a 3D gun model inside the viewmodel socket.
        /// Preserves real-world meter dimensions from PolyOne prefabs (default 1.0f).
        /// </summary>
        public GameObject AttachWeaponModel(GameObject weaponPrefab, Vector3 offset = default, Vector3 euler = default, float scale = 1.0f)
        {
            if (_weaponHolder == null || _weaponHolder == transform)
            {
                Transform socket = transform.Find("Weapon_Socket");
                if (socket == null)
                {
                    GameObject socketGo = new GameObject("Weapon_Socket");
                    socketGo.transform.SetParent(transform, false);
                    socket = socketGo.transform;
                }
                _weaponHolder = socket;
            }

            // Clear previous model children inside dedicated weapon holder only (never touches hands rig)
            for (int i = _weaponHolder.childCount - 1; i >= 0; i--)
            {
                GameObject child = _weaponHolder.GetChild(i).gameObject;
                if (Application.isPlaying)
                {
                    Destroy(child);
                }
                else
                {
                    DestroyImmediate(child);
                }
            }

            if (weaponPrefab == null) return null;

            GameObject instance = Instantiate(weaponPrefab, _weaponHolder);
            instance.name = weaponPrefab.name + "_ViewmodelInstance";
            instance.transform.localPosition = offset;
            instance.transform.localEulerAngles = euler;
            instance.transform.localScale = Vector3.one * (scale > 0.0001f ? scale : 1.0f);

            // Strip colliders from viewmodel so they don't block gameplay raycasts
            Collider[] colliders = instance.GetComponentsInChildren<Collider>();
            foreach (var col in colliders)
            {
                if (Application.isPlaying) Destroy(col);
                else DestroyImmediate(col);
            }

            // Ensure materials have valid supported shaders
            Renderer[] renderers = instance.GetComponentsInChildren<Renderer>();
            foreach (var r in renderers)
            {
                foreach (var mat in r.sharedMaterials)
                {
                    if (mat != null && (mat.shader == null || mat.shader.name == "Hidden/InternalErrorShader" || !mat.shader.isSupported))
                    {
                        Shader fallback = Shader.Find("Universal Render Pipeline/Lit");
                        if (fallback == null) fallback = Shader.Find("Universal Render Pipeline/Simple Lit");
                        if (fallback == null) fallback = Shader.Find("Standard");
                        if (fallback != null) mat.shader = fallback;
                    }
                }
            }

            SetLayerRecursively(instance, gameObject.layer);

            PlayEquipAnimation();
            return instance;
        }
    }
}
