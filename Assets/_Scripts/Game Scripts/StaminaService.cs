using UnityEngine;
using Zenject;

namespace _Scripts.Game_Scripts
{
    public class StaminaService : ITickable, IInitializable
    {
        private float _maxStamina;
        private float _consumptionRate;
        private float _regenRate;
        private float _currentStamina;
        public float CurrentStamina => _currentStamina;
        public float NormalizedStamina => _currentStamina / _maxStamina;

        [Inject]
        public void Construct(StaminaSettings settings)
        {
            _maxStamina = settings.MaxStamina;
            _consumptionRate = settings.ConsumptionRate;
            _regenRate = settings.RegenRate;
        }

        public void Initialize()
        {
            _currentStamina = _maxStamina;
        }

        public void Tick()
        {
            if (Input.GetMouseButton(0))
                _currentStamina -= _consumptionRate * Time.deltaTime;
            else
                _currentStamina += _regenRate * Time.deltaTime;
            _currentStamina = Mathf.Clamp(_currentStamina, 0f, _maxStamina);
        }
    }
}