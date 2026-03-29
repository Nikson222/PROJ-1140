using _Scripts._Infrastructure.Services;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;

namespace _Scripts.Game_Scripts
{
    public class FlightSoundController : MonoBehaviour
    {
        [SerializeField] private AudioSource _flightAudioSource;
        [SerializeField] private float _fadeDuration = 0.1f;
        [SerializeField] private AirplaneController _airplaneController;
        
        private float _targetVolume;
        private AudioService _audioService;

        [Inject]
        private void Construct(AudioService audioService)
        {
            _audioService = audioService;
            _targetVolume = _audioService.SoundVolume;
            _flightAudioSource.volume = _audioService.SoundVolume;
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0) && !_airplaneController.IsGameOver)
            {
                if (!_flightAudioSource.isPlaying)
                {
                    _flightAudioSource.volume = 0;
                    _flightAudioSource.Play();
                    DOTween.To(() => _flightAudioSource.volume, x => _flightAudioSource.volume = x, _targetVolume,
                            _fadeDuration)
                        .SetEase(Ease.InOutSine);
                }
            }

            if (_airplaneController.Stamina == 0 || Input.GetMouseButtonUp(0))
            {
                DOTween.To(() => _flightAudioSource.volume, x => _flightAudioSource.volume = x, 0, _fadeDuration)
                    .SetEase(Ease.InOutSine)
                    .OnComplete(() => _flightAudioSource.Stop());
            }
        }
    }
}