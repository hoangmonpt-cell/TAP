using UnityEngine;

namespace VStrike.Player
{
    /// <summary>
    /// Handles first-person locomotion, velocity state classification, jumping, and collision handling.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement Speeds (m/s)")]
        [SerializeField] private float _runSpeed = 7.0f;
        [SerializeField] private float _walkSpeed = 3.8f;
        [SerializeField] private float _jumpForce = 5.5f;
        [SerializeField] private float _gravity = 18.0f;

        [Header("Grounding")]
        [SerializeField] private float _groundStickOffset = -0.5f;

        private CharacterController _controller;
        private Vector3 _velocity;
        private bool _isGrounded;
        private VelocityState _currentVelocityState = VelocityState.Idle;
        private float _currentHorizontalSpeed = 0f;

        public VelocityState CurrentVelocityState => _currentVelocityState;
        public float CurrentHorizontalSpeed => _currentHorizontalSpeed;
        public Vector3 Velocity => _velocity;
        public bool IsGrounded => _isGrounded;
        public float RunSpeed => _runSpeed;
        public float WalkSpeed => _walkSpeed;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            _isGrounded = _controller.isGrounded;

            if (_isGrounded && _velocity.y < 0)
            {
                _velocity.y = _groundStickOffset;
            }

            // Apply gravity
            _velocity.y -= _gravity * Time.deltaTime;
            _controller.Move(_velocity * Time.deltaTime);

            UpdateVelocityState();
        }

        /// <summary>
        /// Moves the character according to normalized input (X: strafe, Y: forward/back) and walk modifier.
        /// </summary>
        public void Move(Vector2 inputDirection, bool isWalking)
        {
            float targetSpeed = isWalking ? _walkSpeed : _runSpeed;
            Vector3 moveDirection = transform.right * inputDirection.x + transform.forward * inputDirection.y;

            if (moveDirection.sqrMagnitude > 1f)
            {
                moveDirection.Normalize();
            }

            Vector3 horizontalMove = moveDirection * (targetSpeed * Time.deltaTime);
            _controller.Move(horizontalMove);
        }

        /// <summary>
        /// Triggers a vertical jump if grounded.
        /// </summary>
        public bool TryJump()
        {
            if (!_isGrounded) return false;

            _velocity.y = _jumpForce;
            _currentVelocityState = VelocityState.Airborne;
            return true;
        }

        /// <summary>
        /// Directly applies a burst impulse velocity (used by Dash ability).
        /// </summary>
        public void ApplyImpulse(Vector3 impulse)
        {
            _controller.Move(impulse * Time.deltaTime);
        }

        private void UpdateVelocityState()
        {
            Vector3 horizontalVel = new Vector3(_controller.velocity.x, 0f, _controller.velocity.z);
            _currentHorizontalSpeed = horizontalVel.magnitude;

            if (!_isGrounded)
            {
                _currentVelocityState = VelocityState.Airborne;
            }
            else if (_currentHorizontalSpeed < 0.2f)
            {
                _currentVelocityState = VelocityState.Idle;
            }
            else if (_currentHorizontalSpeed <= _walkSpeed + 0.3f)
            {
                _currentVelocityState = VelocityState.Walking;
            }
            else
            {
                _currentVelocityState = VelocityState.Running;
            }
        }
    }
}
