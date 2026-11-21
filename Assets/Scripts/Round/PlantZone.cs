using UnityEngine;

namespace VStrike.Round
{
    public enum SiteId
    {
        SiteA,
        SiteB
    }

    /// <summary>
    /// Designates a valid planting zone on the map (Site A or Site B).
    /// Uses trigger collider or coordinate bounds to verify if player is within bounds.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class PlantZone : MonoBehaviour
    {
        [SerializeField] private SiteId _site = SiteId.SiteA;
        [SerializeField] private float _radius = 8f;

        public SiteId Site => _site;
        public float Radius => _radius;

        private void Reset()
        {
            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                col.isTrigger = true;
            }
        }

        public bool IsPositionInZone(Vector3 worldPosition)
        {
            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                return col.bounds.Contains(worldPosition);
            }

            // Fallback circular radius check
            Vector3 diff = worldPosition - transform.position;
            diff.y = 0;
            return diff.sqrMagnitude <= (_radius * _radius);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = _site == SiteId.SiteA ? new Color(1f, 0.8f, 0.2f, 0.4f) : new Color(0.2f, 0.8f, 1f, 0.4f);
            Gizmos.DrawWireSphere(transform.position, _radius);
        }
    }
}
