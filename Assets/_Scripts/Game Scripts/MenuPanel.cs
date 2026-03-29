using System;
using _Scripts._Infrastructure;
using _Scripts._Infrastructure.Configs;
using _Scripts._Infrastructure.SceneManagement;
using _Scripts._Infrastructure.Services;
using _Scripts.Game_Scripts;
using _Scripts.UI;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace _Scripts.Game
{
    public class MenuPanel : MonoBehaviour
    {
        [SerializeField] private RectTransform _rectTransform;
    
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _setttingsButton;
        [SerializeField] private Button _exitButton;
        [SerializeField] private Button _gameCenterButton;
    
        [SerializeField] private SettingsPanel _settingsPanel;
        [SerializeField] private BetPanel _betPanel;

        private AudioService _audioController;
        private SceneLoader _sceneLoader;
        private PlayerProfile _playerProfile;
    
        private Vector3 _startScale;
    
        [Inject]
        public void Construct(SceneLoader sceneLoader, PlayerProfile playerProfile, AudioService audioController)
        {
            _playerProfile = playerProfile;
            _sceneLoader = sceneLoader;
            _audioController = audioController;
            
            _playButton.onClick.AddListener(OnClickPlay);
            _setttingsButton.onClick.AddListener(OnClickSettings);
            _exitButton.onClick.AddListener(OnClickExit);
        }

        private void Start()
        {
            _startScale = transform.localScale;
        
            _audioController.PlayMusic();
        }
        
        public void Open()
        {
            transform.localScale = Vector3.zero;
            gameObject.SetActive(true);

            _rectTransform.DOScale(_startScale, 0.1f).SetEase(Ease.Linear);
        }

        private void Close(Action onClosed = null)
        {
            _rectTransform.DOScale(Vector3.zero, 0.1f).SetEase(Ease.Linear).OnComplete(() =>
            {
                onClosed?.Invoke();
                gameObject.SetActive(false);
            });
        }

        private void OnClickPlay()
        {
            _audioController.PlaySound(SoundType.ButtonClick);
            Close(() => _betPanel.Open());
        }

        private void OnClickSettings()
        {
            _audioController.PlaySound(SoundType.ButtonClick);
            Close(() => _settingsPanel.Open());
        }
        
        private void OnClickExit()
        {
            Application.Quit();
        }
    }
}
