using UnityEngine;

namespace _Scripts.Game_Scripts
{
    public class ProgressionService
    {
        private readonly AsteroidSettings _settings;
        private float _progressionFactor;

        public ProgressionService(AsteroidSettings settings)
        {
            _settings = settings;
            ResetProgression();
        }

        public void UpdateProgression(float elapsedTime)
        {
            _progressionFactor = Mathf.Min(1f, elapsedTime * _settings.ProgressionSpeedMultiplier);
        }

        public float GetRandomSpeed()
        {
            float currentMaxSpeed = Mathf.Lerp(_settings.InitialSpeed, _settings.MaxSpeed, _progressionFactor);
            return Random.Range(_settings.InitialSpeed, currentMaxSpeed);
        }

        public float GetRandomSize()
        {
            float currentMaxSize = Mathf.Lerp(_settings.InitialSize, _settings.MaxSize, _progressionFactor);
            return Random.Range(_settings.InitialSize, currentMaxSize);
        }

        public float GetRandomSpawnInterval()
        {
            float currentInterval = Mathf.Lerp(_settings.SpawnInterval, _settings.MinSpawnInterval, _progressionFactor);
            return Random.Range(_settings.MinSpawnInterval, currentInterval);
        }

        public int GetMaxAsteroids()
        {
            int currentMaxAsteroids = Mathf.FloorToInt(Mathf.Lerp(_settings.MaxAsteroids, _settings.MaxAsteroids * 2, _progressionFactor));
            return currentMaxAsteroids;
        }

        private void ResetProgression()
        {
            _progressionFactor = 0f;
        }
    }
}