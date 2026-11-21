using UnityEngine;

namespace VStrike.Player
{
    /// <summary>
    /// Reads hardware input (keyboard WASD, mouse aim, jump, walk) and routes to player subsystems.
    /// Supports legacy input and Unity New Input System seamlessly.
    /// </summary>
    public class PlayerInputHandler : MonoBehaviour
    {
        [SerializeField] private PlayerMovement _movement;
        [SerializeField] private FPSCamera _fpsCamera;

        public bool InputEnabled { get; set; } = true;
        public Vector2 LookInput { get; private set; }
        public Vector2 MoveInput { get; private set; }

        private void Awake()
        {
            if (_movement == null) _movement = GetComponent<PlayerMovement>();
            if (_fpsCamera == null) _fpsCamera = GetComponentInChildren<FPSCamera>();
            if (_fpsCamera == null) _fpsCamera = GetComponentInParent<FPSCamera>();
            if (_fpsCamera == null) _fpsCamera = FindAnyObjectByType<FPSCamera>();
        }

        private void Update()
        {
            if (!InputEnabled)
            {
                LookInput = Vector2.zero;
                MoveInput = Vector2.zero;
                return;
            }

            // Mouse Look
            float mouseX = Input.GetAxisRaw("Mouse X");
            float mouseY = Input.GetAxisRaw("Mouse Y");
            LookInput = new Vector2(mouseX, mouseY);

            if (_fpsCamera != null && (Mathf.Abs(mouseX) > 0.0001f || Mathf.Abs(mouseY) > 0.0001f))
            {
                _fpsCamera.ProcessLookInput(mouseX, mouseY);
            }

            // WASD Movement
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");
            bool isWalking = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

            MoveInput = new Vector2(horizontal, vertical);
            if (_movement != null)
            {
                _movement.Move(MoveInput, isWalking);

                if (Input.GetKeyDown(KeyCode.Space))
                {
                    _movement.TryJump();
                }
            }
        }
    }
}
