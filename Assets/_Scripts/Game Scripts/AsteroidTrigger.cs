using _Scripts._Infrastructure.Configs;
using _Scripts._Infrastructure.Services;
using _Scripts.Game;
using UnityEngine;
using Zenject;

namespace _Scripts.Game_Scripts
{
    public class AsteroidTrigger : MonoBehaviour
    {
        [SerializeField] private AirplaneController _airplaneController;
        
        private GameOverPanel _gameOverPanel;
        private ShakeService _shakeService;
        private BetCoefficientService _betCoefficientService;
        private AudioService _audioService;

        private bool _isTriggered = false;

        [Inject]
        public void Construct(GameOverPanel gameOverPanel, ShakeService shakeService, 
            BetCoefficientService betCoefficientService, AudioService audioService)
        {
            _gameOverPanel = gameOverPanel;
            _shakeService = shakeService;
            _betCoefficientService = betCoefficientService;
            _audioService = audioService;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_isTriggered) return;
            
            if (other.gameObject.CompareTag("Asteroid"))
            {
                _audioService.PlaySound(SoundType.AsteroidExplosion);
                _gameOverPanel.Open();
                _shakeService.ShakeCamera();
                _airplaneController.StopMovement();
                _betCoefficientService.StopCoefficient();
                _isTriggered = true;
            }
        }
    }
}