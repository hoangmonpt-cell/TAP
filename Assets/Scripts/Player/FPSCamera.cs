using UnityEngine;

namespace VStrike.Player
{
    /// <summary>
    /// Manages the First-Person perspective camera, mouse look rotation, cursor lock, and weapon recoil kick.
    /// </summary>
    public class FPSCamera : MonoBehaviour
    {
        [Header("Sensitivity & Look Settings")]
        [SerializeField] private float _mouseSensitivity = 2.0f;
        [SerializeField] private float _minPitch = -85f;
        [SerializeField] private float _maxPitch = 85f;
        [SerializeField] private bool _lockCursorOnStart = true;

        [Header("References")]
        [SerializeField] private Transform _cameraTransform;
        [SerializeField] private Transform _characterBody;

        private float _currentPitch = 0f;
        private float _currentYaw = 0f;
        private float _recoilPitchOffset = 0f;
        private float _recoilYawOffset = 0f;
        private float _recoilRecoverySpeed = 12f;

        public float MouseSensitivity
        {
            get => _mouseSensitivity;
            set => _mouseSensitivity = Mathf.Max(0.01f, value);
        }

        public float CurrentPitch => _currentPitch;
        public float CurrentYaw => _currentYaw;
        public float RecoilPitchOffset => _recoilPitchOffset;

        private void Start()
        {
            if (_cameraTransform == null && Camera.main != null)
            {
                _cameraTransform = Camera.main.transform;
            }

            if (_characterBody == null)
            {
                _characterBody = transform;
            }

            if (_lockCursorOnStart)
            {
                SetCursorLock(true);
            }

            Vector3 euler = _characterBody.eulerAngles;
            _currentYaw = euler.y;
        }

        private void Update()
        {
            // Smoothly recover recoil offsets
            if (_recoilPitchOffset > 0.001f)
            {
                _recoilPitchOffset = Mathf.MoveTowards(_recoilPitchOffset, 0f, _recoilRecoverySpeed * Time.deltaTime);
            }

            if (Mathf.Abs(_recoilYawOffset) > 0.001f)
            {
                _recoilYawOffset = Mathf.MoveTowards(_recoilYawOffset, 0f, _recoilRecoverySpeed * Time.deltaTime);
            }
        }

        /// <summary>
        /// Updates the camera look angle with mouse delta input.
        /// </summary>
        public void ProcessLookInput(float deltaX, float deltaY)
        {
            float lookX = deltaX * _mouseSensitivity * 0.1f;
            float lookY = deltaY * _mouseSensitivity * 0.1f;

            _currentYaw += lookX;
            _currentPitch -= lookY;
            _currentPitch = Mathf.Clamp(_currentPitch, _minPitch, _maxPitch);

            ApplyRotation();
        }

        /// <summary>
        /// Applies recoil kick to the camera view.
        /// </summary>
        public void AddRecoil(float pitchKick, float yawKick = 0f)
        {
            _recoilPitchOffset += pitchKick;
            _recoilPitchOffset = Mathf.Clamp(_recoilPitchOffset, 0f, 15f);
            _recoilYawOffset += yawKick;
            ApplyRotation();
        }

        private void ApplyRotation()
        {
            float totalPitch = Mathf.Clamp(_currentPitch - _recoilPitchOffset, _minPitch, _maxPitch);
            float totalYaw = _currentYaw + _recoilYawOffset;

            if (_cameraTransform != null)
            {
                _cameraTransform.localRotation = Quaternion.Euler(totalPitch, 0f, 0f);
            }

            if (_characterBody != null)
            {
                _characterBody.rotation = Quaternion.Euler(0f, totalYaw, 0f);
            }
        }

        public void SetCursorLock(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
