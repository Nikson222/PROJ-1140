using System;
using _Scripts.Game_Scripts;

namespace _Scripts.Game.Services
{
    public class ScoreCounter
    {
        private float _score;
        public float Score => _score;
        public event Action<float, bool> OnScoreChanged;
        

        public void Reset()
        {
            _score = 0;
            OnScoreChanged?.Invoke(_score, false);
        }

        public void SetScore(float score, bool isBonusScore = false)
        {
            _score = score;
            OnScoreChanged?.Invoke(_score, isBonusScore);
        }
    }
}