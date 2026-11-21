using UnityEngine;
using VStrike.Abilities;

namespace VStrike.AI
{
    /// <summary>
    /// Handles AI vision cone (110 deg FOV, 35m range) and LOS checks.
    /// Obstructed by solid obstacles and active Smoke spheres.
    /// </summary>
    public class AIPerception : MonoBehaviour
    {
        [Header("Perception Settings")]
        [SerializeField] private float _viewDistance = 35f;
        [SerializeField] private float _fieldOfViewAngle = 110f;
        [SerializeField] private LayerMask _obstructionMask = ~0; // Default hit everything
        [SerializeField] private Transform _eyeOrigin;

        public float ViewDistance => _viewDistance;
        public float FieldOfViewAngle => _fieldOfViewAngle;

        private void Awake()
        {
            if (_eyeOrigin == null)
            {
                _eyeOrigin = transform;
            }
        }

        public bool CanSeeTarget(Vector3 targetPosition)
        {
            Vector3 eyePos = _eyeOrigin.position;
            Vector3 directionToTarget = targetPosition - eyePos;
            float distance = directionToTarget.magnitude;

            // 1. Distance check
            if (distance > _viewDistance) return false;

            // 2. FOV Cone Angle check
            Vector3 forward = _eyeOrigin.forward;
            float angle = Vector3.Angle(forward, directionToTarget.normalized);
            if (angle > _fieldOfViewAngle * 0.5f) return false;

            // 3. Physical raycast check for wall obstructions
            if (Physics.Raycast(eyePos, directionToTarget.normalized, out RaycastHit hit, distance, _obstructionMask))
            {
                // If it hits an obstacle before the target
                if (hit.distance < distance - 0.2f)
                {
                    return false;
                }
            }

            // 4. Check active smoke spheres
            if (IsObstructedByAnySmoke(eyePos, targetPosition))
            {
                return false;
            }

            return true;
        }

        public bool IsObstructedByAnySmoke(Vector3 start, Vector3 end)
        {
            SmokeSphere[] activeSmokes = Object.FindObjectsByType<SmokeSphere>(FindObjectsSortMode.None);
            for (int i = 0; i < activeSmokes.Length; i++)
            {
                if (activeSmokes[i].IsLineOfSightBlocked(start, end))
                {
                    return true;
                }
            }
            return false;
        }

        private void OnDrawGizmosSelected()
        {
            Transform eye = _eyeOrigin != null ? _eyeOrigin : transform;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(eye.position, _viewDistance);

            Vector3 leftRay = Quaternion.Euler(0, -_fieldOfViewAngle * 0.5f, 0) * eye.forward;
            Vector3 rightRay = Quaternion.Euler(0, _fieldOfViewAngle * 0.5f, 0) * eye.forward;

            Gizmos.color = Color.red;
            Gizmos.DrawRay(eye.position, leftRay * _viewDistance);
            Gizmos.DrawRay(eye.position, rightRay * _viewDistance);
        }
    }
}
