using UnityEngine;

namespace _Scripts.Game_Scripts
{
    [CreateAssetMenu(menuName = "Game/StaminaSettings")]
    public class StaminaSettings : ScriptableObject
    {
        [SerializeField] private float _maxStamina = 100f;
        [SerializeField] private float _consumptionRate = 10f;
        [SerializeField] private float _regenRate = 5f;

        public float MaxStamina => _maxStamina;
        public float ConsumptionRate => _consumptionRate;
        public float RegenRate => _regenRate;
    }
}