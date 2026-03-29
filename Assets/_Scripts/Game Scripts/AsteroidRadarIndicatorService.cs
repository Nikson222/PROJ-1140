using UnityEngine;
using Zenject;

namespace _Scripts.Game_Scripts
{
    public class AsteroidRadarIndicatorService : IInitializable
    {
        private readonly AsteroidRadarIndicator.Pool _indicatorPool;
        private readonly RectTransform _innerCircleTransform;

        public AsteroidRadarIndicatorService(
            AsteroidRadarIndicator.Pool indicatorPool, 
            [Inject(Id = "RadarCircle")] RectTransform innerCircleTransform)
        {
            _indicatorPool = indicatorPool;
            _innerCircleTransform = innerCircleTransform;
        }

        public void Initialize() { }

        public AsteroidRadarIndicator SpawnIndicator(Vector2 direction)
        {
            float radarRadius = _innerCircleTransform.rect.width * 0.5f;
            Vector2 indicatorPos = -direction.normalized * radarRadius;

            var indicator = _indicatorPool.Spawn();
            indicator.RectTransform.SetParent(_innerCircleTransform, false);
            indicator.RectTransform.anchoredPosition = indicatorPos;
            float computedAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 180f;
            float angle = computedAngle + indicator.RotationAngleOffset;
            indicator.RectTransform.rotation = Quaternion.Euler(0f, 0f, angle);
            return indicator;
        }

        public void DespawnIndicator(AsteroidRadarIndicator indicator)
        {
            _indicatorPool.Despawn(indicator);
        }
    }
}