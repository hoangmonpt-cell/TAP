using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace VStrike.UI
{
    /// <summary>
    /// Displays 'X' hit-marker feedback upon hitting an enemy:
    /// - White / Red for body & leg shots (sharp tick).
    /// - Golden Yellow for lethal Headshots (clean chime sound).
    /// </summary>
    public class HitMarkerUI : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] private Image _markerImage;
        [SerializeField] private float _displayDuration = 0.15f;

        [Header("Colors")]
        [SerializeField] private Color _bodyHitColor = new Color(1f, 1f, 1f, 0.9f); // Crisp White/Red
        [SerializeField] private Color _headshotColor = new Color(1f, 0.85f, 0.2f, 1.0f); // Bright Gold

        [Header("Audio")]
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _bodyHitClip;
        [SerializeField] private AudioClip _headshotChimeClip;

        private Coroutine _displayCoroutine;

        public Color BodyHitColor => _bodyHitColor;
        public Color HeadshotColor => _headshotColor;

        private void Awake()
        {
            if (_markerImage != null)
            {
                _markerImage.gameObject.SetActive(false);
            }
        }

        public void TriggerHitMarker(bool isHeadshot)
        {
            if (_markerImage == null) return;

            Color targetColor = isHeadshot ? _headshotColor : _bodyHitColor;
            _markerImage.color = targetColor;

            if (_audioSource != null)
            {
                AudioClip clipToPlay = isHeadshot ? _headshotChimeClip : _bodyHitClip;
                if (clipToPlay != null)
                {
                    _audioSource.PlayOneShot(clipToPlay);
                }
            }

            if (_displayCoroutine != null)
            {
                StopCoroutine(_displayCoroutine);
            }

            _displayCoroutine = StartCoroutine(ShowMarkerRoutine());
        }

        private IEnumerator ShowMarkerRoutine()
        {
            _markerImage.gameObject.SetActive(true);
            yield return new WaitForSeconds(_displayDuration);
            _markerImage.gameObject.SetActive(false);
            _displayCoroutine = null;
        }
    }
}
