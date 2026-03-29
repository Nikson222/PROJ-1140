using UnityEngine;

namespace _Scripts.Game_Scripts
{
    [CreateAssetMenu(menuName = "Game/AsteroidSettings")]
    public class AsteroidSettings : ScriptableObject
    {
        [Header("Speed Settings")]
        [SerializeField] private float _initialSpeed = 2f;
        [SerializeField] private float _maxSpeed = 6f;
        [SerializeField] private float _speedIncrement = 0.5f;

        [Header("Size Settings")]
        [SerializeField] private float _initialSize = 1f;
        [SerializeField] private float _maxSize = 3f;
        [SerializeField] private float _sizeIncrement = 0.2f;

        [Header("Spawn Settings")]
        [SerializeField] private float _spawnInterval = 3f;
        [SerializeField] private float _minSpawnInterval = 1f;
        [SerializeField] private int _maxAsteroids = 5;

        [Header("Progression Settings")]
        [SerializeField] private float _progressionSpeedMultiplier = 0.3f;  

        public float InitialSpeed => _initialSpeed;
        public float MaxSpeed => _maxSpeed;
        public float SpeedIncrement => _speedIncrement;

        public float InitialSize => _initialSize;
        public float MaxSize => _maxSize;
        public float SizeIncrement => _sizeIncrement;

        public float SpawnInterval => _spawnInterval;
        public float MinSpawnInterval => _minSpawnInterval;

        public int MaxAsteroids => _maxAsteroids;
        public float ProgressionSpeedMultiplier => _progressionSpeedMultiplier;
    }
}