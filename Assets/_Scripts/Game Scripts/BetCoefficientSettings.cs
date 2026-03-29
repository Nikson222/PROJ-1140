using UnityEngine;

namespace _Scripts.Game_Scripts
{
    [CreateAssetMenu(fileName = "BetCoefficientSettings", menuName = "Game/BetCoefficientSettings")]
    public class BetCoefficientSettings : ScriptableObject
    {
        public float minGrowthMultiplier = 1f;
        public float maxGrowthMultiplier = 2f;
        public float timeGrowthFactor = 1f;
    }
}