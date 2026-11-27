using System.Collections.Generic;
using UnityEngine;
using VStrike.Combat;

namespace VStrike.Characters
{
    public enum BodyRegion
    {
        Head,
        Neck,
        Chest,
        Abdomen,
        Pelvis,
        UpperArm_L,
        Forearm_L,
        Hand_L,
        UpperArm_R,
        Forearm_R,
        Hand_R,
        Thigh_L,
        LowerLeg_L,
        Foot_L,
        Thigh_R,
        LowerLeg_R,
        Foot_R
    }

    /// <summary>
    /// Phase 05 & 08: Full Body Hitbox System with 17 Distinct Hitboxes.
    /// Maps 17 joints to 3 Tactical Damage Zones (Head x4.0, Body x1.0, Leg x0.75).
    /// Prevents duplicate damage, tracks animated joint poses, and provides Gizmo debugging.
    /// </summary>
    [DisallowMultipleComponent]
    public class ModularHitboxSystem : MonoBehaviour
    {
        [System.Serializable]
        public class HitboxEntry
        {
            public BodyRegion region;
            public HitboxType damageZone;
            public Transform jointTarget;
            public Collider hitboxCollider;
            public HitboxComponent component;
            public Vector3 offset;
        }

        [Header("Damageable Link")]
        [SerializeField] private Damageable _damageable;

        [Header("17 Hitbox Definitions")]
        [SerializeField] private List<HitboxEntry> _hitboxes = new List<HitboxEntry>();

        [Header("Debug Visualization")]
        [SerializeField] private bool _drawHitboxGizmos = true;

        // Damage zone multipliers (Valorant standard)
        public const float MULTIPLIER_HEAD = 4.0f;
        public const float MULTIPLIER_BODY = 1.0f;
        public const float MULTIPLIER_LEG = 0.75f;

        public IReadOnlyList<HitboxEntry> Hitboxes => _hitboxes;
        public int HitboxCount => _hitboxes.Count;

        private void Awake()
        {
            if (_damageable == null)
            {
                _damageable = GetComponentInParent<Damageable>();
            }

            // Ensure colliders are initialized
            foreach (var hb in _hitboxes)
            {
                if (hb.hitboxCollider != null && hb.component == null)
                {
                    hb.component = hb.hitboxCollider.GetComponent<HitboxComponent>();
                    if (hb.component == null)
                    {
                        hb.component = hb.hitboxCollider.gameObject.AddComponent<HitboxComponent>();
                    }
                    hb.component.Initialize(hb.damageZone, _damageable);
                }
            }
        }

        public void SetDamageable(Damageable damageable)
        {
            _damageable = damageable;
            foreach (var hb in _hitboxes)
            {
                if (hb.component != null)
                {
                    hb.component.Initialize(hb.damageZone, _damageable);
                }
                else if (hb.hitboxCollider != null)
                {
                    hb.component = hb.hitboxCollider.GetComponent<HitboxComponent>();
                    if (hb.component == null)
                    {
                        hb.component = hb.hitboxCollider.gameObject.AddComponent<HitboxComponent>();
                    }
                    hb.component.Initialize(hb.damageZone, _damageable);
                }
            }
        }

        private void LateUpdate()
        {
            // Keep hitboxes bound to animated / posed joint transforms
            for (int i = 0; i < _hitboxes.Count; i++)
            {
                var entry = _hitboxes[i];
                if (entry.jointTarget != null && entry.hitboxCollider != null)
                {
                    entry.hitboxCollider.transform.position = entry.jointTarget.position + entry.jointTarget.TransformDirection(entry.offset);
                    entry.hitboxCollider.transform.rotation = entry.jointTarget.rotation;
                }
            }
        }

        public void RegisterHitbox(BodyRegion region, HitboxType zone, Transform joint, Collider col, Vector3 offset = default)
        {
            HitboxComponent comp = col.GetComponent<HitboxComponent>();
            if (comp == null) comp = col.gameObject.AddComponent<HitboxComponent>();
            comp.Initialize(zone, _damageable);

            _hitboxes.Add(new HitboxEntry
            {
                region = region,
                damageZone = zone,
                jointTarget = joint,
                hitboxCollider = col,
                component = comp,
                offset = offset
            });
        }

        private void OnDrawGizmos()
        {
            if (!_drawHitboxGizmos || _hitboxes == null) return;

            foreach (var hb in _hitboxes)
            {
                if (hb.hitboxCollider == null) continue;

                // Color coding per specification:
                // Head: Red, Body: Blue, Arm/Hand: Green, Leg: Purple, Foot: Orange
                Color gizmoColor = hb.region switch
                {
                    BodyRegion.Head => Color.red,
                    BodyRegion.Neck or BodyRegion.Chest or BodyRegion.Abdomen or BodyRegion.Pelvis => Color.blue,
                    BodyRegion.UpperArm_L or BodyRegion.Forearm_L or BodyRegion.Hand_L or
                    BodyRegion.UpperArm_R or BodyRegion.Forearm_R or BodyRegion.Hand_R => Color.green,
                    BodyRegion.Thigh_L or BodyRegion.LowerLeg_L or BodyRegion.Thigh_R or BodyRegion.LowerLeg_R => new Color(0.6f, 0.1f, 0.8f),
                    BodyRegion.Foot_L or BodyRegion.Foot_R => new Color(1.0f, 0.5f, 0.0f),
                    _ => Color.white
                };

                Gizmos.color = new Color(gizmoColor.r, gizmoColor.g, gizmoColor.b, 0.45f);

                Matrix4x4 prevMatrix = Gizmos.matrix;
                Gizmos.matrix = Matrix4x4.TRS(hb.hitboxCollider.bounds.center, hb.hitboxCollider.transform.rotation, Vector3.one);

                if (hb.hitboxCollider is BoxCollider box)
                {
                    Gizmos.DrawWireCube(Vector3.zero, box.size);
                }
                else if (hb.hitboxCollider is SphereCollider sphere)
                {
                    Gizmos.DrawWireSphere(Vector3.zero, sphere.radius);
                }
                else if (hb.hitboxCollider is CapsuleCollider cap)
                {
                    Gizmos.DrawWireSphere(Vector3.zero, cap.radius);
                }

                Gizmos.matrix = prevMatrix;
            }
        }
    }
}
