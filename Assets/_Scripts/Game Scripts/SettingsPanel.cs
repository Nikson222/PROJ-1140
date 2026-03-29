using System.Collections.Generic;
using _Scripts._Infrastructure.Configs;
using _Scripts._Infrastructure.Services;
using _Scripts.Game;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace _Scripts.UI
{
    public class SettingsPanel : MonoBehaviour
    {
        [SerializeField] private Button _closeButton;
        [SerializeField] private RectTransform _rectTransform;
        [SerializeField] private Slider _soundSlider;
        [SerializeField] private Slider _musicSlider;
        [SerializeField] private MenuPanel _menuPanel;

        private Vector3 _startScale;
        private AudioService _audioController;

        private float _lastSoundVolume;
        private float _lastMusicVolume;

        private const float VolumeThreshold = 0.1f;

        private void Awake()
        {
            _startScale = transform.localScale;

            _lastSoundVolume = _audioController.SoundVolume;
            _lastMusicVolume = _audioController.MusicVolume;

            _soundSlider.onValueChanged.AddListener(SetSound);
            _musicSlider.onValueChanged.AddListener(SetMusic);

            _soundSlider.value = _lastSoundVolume;
            _musicSlider.value = _lastMusicVolume;

            gameObject.SetActive(false);
        }

        [Inject]
        public void Construct(AudioService audioController)
        {
            _audioController = audioController;

            _closeButton.onClick.AddListener(Close);
        }

        public void Open()
        {
            transform.localScale = Vector3.zero;
            gameObject.SetActive(true);

            _rectTransform.DOScale(_startScale, 0.1f).SetEase(Ease.Linear);
        }

        private void Close()
        {
            _audioController.PlaySound(SoundType.ButtonClick);

            _rectTransform.DOScale(Vector3.zero, 0.1f).SetEase(Ease.Linear).OnComplete(() =>
            {
                gameObject.SetActive(false);
                _menuPanel.Open();
            });
        }

        private void SetSound(float volume)
        {
            if (Mathf.Abs(volume - _lastSoundVolume) >= VolumeThreshold)
            {
                _audioController.PlaySound(SoundType.Slider);
                _lastSoundVolume = volume;
            }

            _audioController.SoundVolume = volume;
        }

        private void SetMusic(float volume)
        {
            if (Mathf.Abs(volume - _lastMusicVolume) >= VolumeThreshold)
            {
                _audioController.PlaySound(SoundType.Slider);
                _lastMusicVolume = volume;
            }

            _audioController.MusicVolume = volume;
        }
    }
}
