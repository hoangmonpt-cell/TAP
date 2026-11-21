using System;
using UnityEngine;

namespace VStrike.Round
{
    public enum SpikeState
    {
        Carried,
        Dropped,
        Planting,
        Planted,
        Defusing,
        Defused,
        Detonated
    }

    /// <summary>
    /// Controls the lifecycle of the Spike device:
    /// - 4.0s plant duration
    /// - 45.0s detonation timer with increasing beep rate
    /// - 7.0s defusal duration with a 50% (3.5s) checkpoint
    /// </summary>
    public class SpikeController : MonoBehaviour
    {
        public const float PLANT_DURATION = 4.0f;
        public const float DETONATION_TIME = 45.0f;
        public const float DEFUSE_DURATION = 7.0f;
        public const float DEFUSE_CHECKPOINT = 3.5f;
        public const float INTERACTION_RADIUS = 3.5f;

        [Header("State")]
        [SerializeField] private SpikeState _state = SpikeState.Carried;
        [SerializeField] private float _plantProgress = 0f;
        [SerializeField] private float _defuseProgress = 0f;
        [SerializeField] private float _timeUntilDetonation = DETONATION_TIME;
        [SerializeField] private SiteId _plantedSite = SiteId.SiteA;

        private float _nextBeepTime = 0f;

        public SpikeState State => _state;
        public float PlantProgress => _plantProgress;
        public float DefuseProgress => _defuseProgress;
        public float TimeUntilDetonation => _timeUntilDetonation;
        public SiteId PlantedSite => _plantedSite;

        public event Action OnPlantStarted;
        public event Action<SiteId> OnPlanted;
        public event Action OnDefuseStarted;
        public event Action OnDefused;
        public event Action OnDetonated;
        public event Action OnBeep;
        public event Action<float> OnTimerTick;

        private void Update()
        {
            if (_state == SpikeState.Planted || _state == SpikeState.Defusing)
            {
                UpdateDetonationTimer(Time.deltaTime);
            }
        }

        public void UpdateDetonationTimer(float deltaTime)
        {
            if (_state != SpikeState.Planted && _state != SpikeState.Defusing) return;

            _timeUntilDetonation -= deltaTime;
            OnTimerTick?.Invoke(_timeUntilDetonation);

            // Beep frequency scaling: 1.5s/beep when >10s, 4.0 beeps/sec (0.25s interval) when <10s
            float interval = _timeUntilDetonation > 10.0f ? 1.5f : 0.25f;
            if (Time.time >= _nextBeepTime)
            {
                _nextBeepTime = Time.time + interval;
                OnBeep?.Invoke();
            }

            if (_timeUntilDetonation <= 0f)
            {
                _timeUntilDetonation = 0f;
                _state = SpikeState.Detonated;
                OnDetonated?.Invoke();
            }
        }

        public bool TryStartPlant(SiteId site)
        {
            if (_state != SpikeState.Carried && _state != SpikeState.Dropped) return false;

            _state = SpikeState.Planting;
            _plantedSite = site;
            _plantProgress = 0f;
            OnPlantStarted?.Invoke();
            return true;
        }

        public bool ProgressPlant(float deltaTime)
        {
            if (_state != SpikeState.Planting) return false;

            _plantProgress += deltaTime;
            if (_plantProgress >= PLANT_DURATION)
            {
                _plantProgress = PLANT_DURATION;
                _state = SpikeState.Planted;
                _timeUntilDetonation = DETONATION_TIME;
                _nextBeepTime = Time.time;
                OnPlanted?.Invoke(_plantedSite);
                return true;
            }

            return false;
        }

        public void CancelPlant()
        {
            if (_state == SpikeState.Planting)
            {
                _plantProgress = 0f;
                _state = SpikeState.Carried;
            }
        }

        public bool TryStartDefuse()
        {
            if (_state != SpikeState.Planted) return false;

            _state = SpikeState.Defusing;
            OnDefuseStarted?.Invoke();
            return true;
        }

        public bool ProgressDefuse(float deltaTime)
        {
            if (_state != SpikeState.Defusing) return false;

            _defuseProgress += deltaTime;
            if (_defuseProgress >= DEFUSE_DURATION)
            {
                _defuseProgress = DEFUSE_DURATION;
                _state = SpikeState.Defused;
                OnDefused?.Invoke();
                return true;
            }

            return false;
        }

        public void CancelDefuse()
        {
            if (_state == SpikeState.Defusing)
            {
                _state = SpikeState.Planted;
                // If past halfway checkpoint (3.5s), retain 3.5s progress
                if (_defuseProgress >= DEFUSE_CHECKPOINT)
                {
                    _defuseProgress = DEFUSE_CHECKPOINT;
                }
                else
                {
                    _defuseProgress = 0f;
                }
            }
        }
    }
}
