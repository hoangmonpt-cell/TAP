using UnityEngine;
using VStrike.Weapons;

namespace VStrike.UI
{
    /// <summary>
    /// Controls dynamic 4-line crosshair reticle:
    /// Contracts when standing still (pinpoint accuracy).
    /// Expands dynamically based on movement velocity and spray spread angles.
    /// </summary>
    public class CrosshairDynamic : MonoBehaviour
    {
        [Header("Crosshair Elements")]
        [SerializeField] private RectTransform _topLine;
        [SerializeField] private RectTransform _bottomLine;
        [SerializeField] private RectTransform _leftLine;
        [SerializeField] private RectTransform _rightLine;
        [SerializeField] private RectTransform _centerDot;

        [Header("Spread Settings")]
        [SerializeField] private float _baseGap = 6f;
        [SerializeField] private float _spreadMultiplier = 12f;
        [SerializeField] private float _lerpSpeed = 20f;

        private float _currentGap;
        private WeaponController _activeWeapon;

        public float CurrentGap => _currentGap;

        public void BindWeapon(WeaponController weapon)
        {
            _activeWeapon = weapon;
        }

        private void Awake()
        {
            _currentGap = _baseGap;
        }

        private void Update()
        {
            float targetGap = CalculateTargetGap();
            _currentGap = Mathf.Lerp(_currentGap, targetGap, Time.deltaTime * _lerpSpeed);
            ApplyGapToReticle(_currentGap);
        }

        public float CalculateTargetGap()
        {
            if (_activeWeapon == null) return _baseGap;

            float spreadAngle = _activeWeapon.CurrentSpreadAngle;
            return _baseGap + (spreadAngle * _spreadMultiplier);
        }

        private void ApplyGapToReticle(float gap)
        {
            if (_topLine != null) _topLine.anchoredPosition = new Vector2(0f, gap);
            if (_bottomLine != null) _bottomLine.anchoredPosition = new Vector2(0f, -gap);
            if (_leftLine != null) _leftLine.anchoredPosition = new Vector2(-gap, 0f);
            if (_rightLine != null) _rightLine.anchoredPosition = new Vector2(gap, 0f);
        }

        public void SetDirectGap(float gap)
        {
            _currentGap = gap;
            ApplyGapToReticle(gap);
        }
    }
}
