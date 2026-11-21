using System.Collections.Generic;
using UnityEngine;

namespace VStrike.Abilities
{
    /// <summary>
    /// Represents an active tactical smoke sphere that blocks visual line of sight and raycasts.
    /// </summary>
    [ExecuteAlways]
    public class SmokeSphere : MonoBehaviour
    {
        [Header("Smoke Parameters")]
        [SerializeField] private float _targetRadius = 4.5f;
        [SerializeField] private float _expansionDuration = 0.3f;
        [SerializeField] private float _lifetime = 12.0f;

        private float _currentRadius = 0f;
        private float _elapsedTime = 0f;
        private bool _isDissipating = false;

        private static readonly List<SmokeSphere> s_activeSmokes = new List<SmokeSphere>();
        public static IReadOnlyList<SmokeSphere> ActiveSmokes => s_activeSmokes;

        public float TargetRadius => _targetRadius;
        public float CurrentRadius => _currentRadius;
        public float Lifetime => _lifetime;
        public bool IsActive => gameObject.activeInHierarchy && !_isDissipating;

        private void OnEnable()
        {
            if (!s_activeSmokes.Contains(this))
            {
                s_activeSmokes.Add(this);
            }
            _elapsedTime = 0f;
            _currentRadius = Application.isPlaying ? 0f : _targetRadius;
            _isDissipating = false;
            transform.localScale = Application.isPlaying ? Vector3.zero : Vector3.one * (_targetRadius * 2f);
        }

        private void OnDisable()
        {
            s_activeSmokes.Remove(this);
        }

        private void Update()
        {
            _elapsedTime += Time.deltaTime;

            // Expand in initial 0.3s
            if (_elapsedTime < _expansionDuration)
            {
                float t = _elapsedTime / _expansionDuration;
                _currentRadius = Mathf.Lerp(0f, _targetRadius, t);
            }
            else
            {
                _currentRadius = _targetRadius;
            }

            transform.localScale = Vector3.one * (_currentRadius * 2f);

            // Dissipate after lifetime
            if (_elapsedTime >= _lifetime && !_isDissipating)
            {
                _isDissipating = true;
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Mathematically verifies if a line segment between two 3D points intersects any active smoke sphere volume.
        /// Ultra-fast and 100% deterministic for AI sight perception checks.
        /// </summary>
        public static bool IsLineOfSightBlocked(Vector3 from, Vector3 to)
        {
            Vector3 rayDir = to - from;
            float rayLength = rayDir.magnitude;
            if (rayLength < 0.001f) return false;

            Vector3 normRayDir = rayDir / rayLength;

            for (int i = 0; i < s_activeSmokes.Count; i++)
            {
                SmokeSphere smoke = s_activeSmokes[i];
                if (smoke == null || !smoke.IsActive) continue;

                Vector3 toSphere = smoke.transform.position - from;
                float projection = Vector3.Dot(toSphere, normRayDir);

                // Check if closest point is within the segment [from, to]
                float clampedProj = Mathf.Clamp(projection, 0f, rayLength);
                Vector3 closestPoint = from + normRayDir * clampedProj;

                float distSq = (smoke.transform.position - closestPoint).sqrMagnitude;
                float radius = smoke._currentRadius > 0.001f ? smoke._currentRadius : smoke._targetRadius;
                if (distSq <= radius * radius)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
