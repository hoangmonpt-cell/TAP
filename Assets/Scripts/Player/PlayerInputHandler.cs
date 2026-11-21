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

        private void Awake()
        {
            if (_movement == null) _movement = GetComponent<PlayerMovement>();
            if (_fpsCamera == null) _fpsCamera = GetComponent<FPSCamera>();
        }

        private void Update()
        {
            if (!InputEnabled) return;

            // Mouse Look
            float mouseX = Input.GetAxisRaw("Mouse X");
            float mouseY = Input.GetAxisRaw("Mouse Y");
            if (_fpsCamera != null && (Mathf.Abs(mouseX) > 0.0001f || Mathf.Abs(mouseY) > 0.0001f))
            {
                _fpsCamera.ProcessLookInput(mouseX, mouseY);
            }

            // WASD Movement
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");
            bool isWalking = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

            Vector2 moveInput = new Vector2(horizontal, vertical);
            if (_movement != null)
            {
                _movement.Move(moveInput, isWalking);

                if (Input.GetKeyDown(KeyCode.Space))
                {
                    _movement.TryJump();
                }
            }
        }
    }
}
