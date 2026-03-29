using System;
using _Scripts.Game.Services;
using UnityEngine;
using Zenject;

namespace _Scripts.Game_Scripts
{
    public class BetCoefficientService : ITickable, IInitializable
    {
        public float CurrentCoefficient { get; private set; } = 0f;

        private bool _isActive = false;
        private readonly float _minGrowthMultiplier;
        private readonly float _maxGrowthMultiplier;
        private readonly float _timeGrowthFactor;
        private readonly Camera _camera;
        private readonly AirplaneController _airplane;

        private ScoreCounter _scoreCounter;
        
        private float _elapsedTime = 0f;

        public BetCoefficientService(Camera camera, AirplaneController airplane, BetCoefficientSettings settings, ScoreCounter scoreCounter)
        {
            _camera = camera;
            _airplane = airplane;
            _scoreCounter = scoreCounter;
            _minGrowthMultiplier = settings.minGrowthMultiplier;
            _maxGrowthMultiplier = settings.maxGrowthMultiplier;
            _timeGrowthFactor = settings.timeGrowthFactor;
        }

        public void Initialize()
        {
            StartCoefficient();
        }

        private void StartCoefficient()
        {
            _isActive = true;
            CurrentCoefficient = 0f;
            _elapsedTime = 0f;
        }

        public void StopCoefficient()
        {
            _isActive = false;
        }

        public void Tick()
        {
            if (!_isActive)
                return;

            _elapsedTime += Time.deltaTime;

            Vector3 viewportPos = _camera.WorldToViewportPoint(_airplane.transform.position);
            float positionFactor = (viewportPos.x + viewportPos.y) / 2f;
            float positionMultiplier = Mathf.Lerp(_minGrowthMultiplier, _maxGrowthMultiplier, positionFactor);
            CurrentCoefficient += positionMultiplier * (1f + _elapsedTime * _timeGrowthFactor) * Time.deltaTime;
            _scoreCounter.SetScore(CurrentCoefficient, false);
        }

    }
}