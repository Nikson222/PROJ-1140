using System.Collections;
using UnityEngine;
using Zenject;

namespace _Scripts.Game_Scripts
{
    public class AsteroidSpawner : MonoBehaviour
    {
        [SerializeField] private AsteroidSettings _asteroidSettings;
        [SerializeField] private Transform _spawnParent;
        [SerializeField] private float _indicatorInset = 0.5f;
        [SerializeField] private float _asteroidSpawnDelay = 1f;

        private float _spawnTimer;
        private int _currentAsteroidCount;

        private Asteroid.Pool _asteroidPool;
        private AsteroidRadarIndicatorService _radarIndicatorService;
        private ProgressionService _progressionService;

        [Inject]
        private void Construct(Asteroid.Pool asteroidPool, AsteroidRadarIndicatorService radarIndicatorService,
            ProgressionService progressionService)
        {
            _asteroidPool = asteroidPool;
            _radarIndicatorService = radarIndicatorService;
            _progressionService = progressionService;
        }

        private void Start()
        {
            _spawnTimer = _progressionService.GetRandomSpawnInterval();
        }

        private void Update()
        {
            _progressionService.UpdateProgression(Time.timeSinceLevelLoad);

            _spawnTimer -= Time.deltaTime;
            if (_spawnTimer <= 0f && _currentAsteroidCount < _progressionService.GetMaxAsteroids())
            {
                StartCoroutine(SpawnAsteroidWithIndicator());
                _spawnTimer = _progressionService.GetRandomSpawnInterval();
            }
        }

        private IEnumerator SpawnAsteroidWithIndicator()
        {
            float angleRad = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad)).normalized;

            Vector2 spawnPos = GetAsteroidSpawnPosition(direction);

            var indicator = _radarIndicatorService.SpawnIndicator(direction);

            yield return new WaitForSeconds(_asteroidSpawnDelay);

            float randomSpeed = _progressionService.GetRandomSpeed();
            float randomSize = _progressionService.GetRandomSize();

            Asteroid asteroid = _asteroidPool.Spawn();
            asteroid.transform.SetParent(_spawnParent, false);
            asteroid.transform.position = spawnPos;
            asteroid.Initialize(direction, randomSpeed, randomSize);
            _currentAsteroidCount++;

            yield return new WaitUntil(() => IsOnScreen(asteroid.transform.position));
            _radarIndicatorService.DespawnIndicator(indicator);

            StartCoroutine(DespawnAsteroidAfterTime(asteroid, 10f));
        }

        private IEnumerator DespawnAsteroidAfterTime(Asteroid asteroid, float time)
        {
            yield return new WaitForSeconds(time);
            _asteroidPool.Despawn(asteroid);
            _currentAsteroidCount--;
        }

        private Vector2 GetAsteroidSpawnPosition(Vector2 direction)
        {
            Camera cam = Camera.main;
            float z = 10f;
            Vector3 bottomLeft = cam.ViewportToWorldPoint(new Vector3(0, 0, z));
            Vector3 topRight = cam.ViewportToWorldPoint(new Vector3(1, 1, z));
            Rect screenRect = new Rect(bottomLeft.x, bottomLeft.y, topRight.x - bottomLeft.x, topRight.y - bottomLeft.y);
            Vector2 screenCenter = screenRect.center;

            float distanceToCorner = Vector2.Distance(screenCenter, new Vector2(bottomLeft.x, bottomLeft.y));
            float spawnDistance = distanceToCorner + 1f;
            return screenCenter - direction * spawnDistance;
        }

        private Vector2 GetIndicatorPosition(Vector2 spawn, Vector2 direction)
        {
            Camera cam = Camera.main;
            float z = 10f;
            Vector3 bottomLeft = cam.ViewportToWorldPoint(new Vector3(0, 0, z));
            Vector3 topRight = cam.ViewportToWorldPoint(new Vector3(1, 1, z));
            Rect screenRect = new Rect(bottomLeft.x, bottomLeft.y, topRight.x - bottomLeft.x, topRight.y - bottomLeft.y);

            Vector2 entryPoint = IntersectRayWithRect(spawn, direction, screenRect);
            return entryPoint + direction * _indicatorInset;
        }

        private Vector2 IntersectRayWithRect(Vector2 origin, Vector2 dir, Rect rect)
        {
            float tMin = 0f;
            float tMax = 10000f;

            if (!Mathf.Approximately(dir.x, 0f))
            {
                float t1 = (rect.xMin - origin.x) / dir.x;
                float t2 = (rect.xMax - origin.x) / dir.x;
                tMin = Mathf.Max(tMin, Mathf.Min(t1, t2));
                tMax = Mathf.Min(tMax, Mathf.Max(t1, t2));
            }
            else if (origin.x < rect.xMin || origin.x > rect.xMax)
            {
                return origin;
            }

            if (!Mathf.Approximately(dir.y, 0f))
            {
                float t1 = (rect.yMin - origin.y) / dir.y;
                float t2 = (rect.yMax - origin.y) / dir.y;
                tMin = Mathf.Max(tMin, Mathf.Min(t1, t2));
                tMax = Mathf.Min(tMax, Mathf.Max(t1, t2));
            }
            else if (origin.y < rect.yMin || origin.y > rect.yMax)
            {
                return origin;
            }

            return origin + dir * tMin;
        }

        private bool IsOnScreen(Vector3 worldPos)
        {
            Camera cam = Camera.main;
            Vector3 viewportPos = cam.WorldToViewportPoint(worldPos);
            return viewportPos.x is >= 0 and <= 1 && viewportPos.y is >= 0 and <= 1;
        }
    }
}
