using System;

namespace _Scripts.Data
{
    [Serializable]
    public class PlayerProfileData : SaveData
    {
        public readonly int Currency;
        public readonly float MaxScore;
        
        public PlayerProfileData(int currency, float maxScore)
        {
            Currency = currency;
            MaxScore = maxScore;
        }
    }
}