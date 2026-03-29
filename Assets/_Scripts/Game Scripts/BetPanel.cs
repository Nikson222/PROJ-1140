using System;
using System.Collections.Generic;
using _Scripts._Infrastructure;
using _Scripts._Infrastructure.Configs;
using _Scripts._Infrastructure.SceneManagement;
using _Scripts._Infrastructure.Services;
using _Scripts.Game;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;

namespace _Scripts.Game_Scripts
{
    public class BetPanel : MonoBehaviour
    {
        [SerializeField] private int _minBet;
        [SerializeField] private int _BetStep;
        
        [SerializeField] private RectTransform _rectTransform;
        [SerializeField] private RectTransform _popupRectTransform;
        
        [SerializeField] private Text _amountText;
        [SerializeField] private Button _increaseBetButton;
        [SerializeField] private Button _decreaseBetButton;
        
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _returnButton;

        [SerializeField] private MenuPanel _menuPanel;


        private PlayerProfile _playerProfile;
        private AudioService _audioController;
        private SceneLoader _sceneLoader;
        private PopupTextService _popupTextService;

        private Vector3 _startScale;

        [Inject]
        private void Construct(PlayerProfile playerProfile, AudioService audioController,
            SceneLoader sceneLoader, PopupTextService popupTextService)
        {
            _playerProfile = playerProfile;
            _audioController = audioController;
            _sceneLoader = sceneLoader;
            _popupTextService = popupTextService;
        }

        private void Awake()
        {
            _amountText.text = _minBet.ToString();
            _playerProfile.SetBet(_minBet);
            
            _startScale = transform.localScale;
            gameObject.SetActive(false);
        }

        private void Start()
        {
            _increaseBetButton.onClick.AddListener(OnIncreaseBet);
            _decreaseBetButton.onClick.AddListener(OnDecreaseBet);
            _playButton.onClick.AddListener(OnPlayClick);
            _returnButton.onClick.AddListener(OnReturnClick);
        }

        private void OnIncreaseBet()
        {
            int newBet = _playerProfile.CurrentBet + _BetStep;
            if(_playerProfile.Currency < newBet)
                newBet = _playerProfile.Currency;
            
            _audioController.PlaySound(SoundType.ButtonClick);
            _playerProfile.SetBet(newBet);
            _amountText.text = newBet.ToString();
        }

        private void OnDecreaseBet()
        {
            int newBet = _playerProfile.CurrentBet - _BetStep;
            if (newBet < _minBet)
                return;
            
            _audioController.PlaySound(SoundType.ButtonClick);
            _playerProfile.SetBet(newBet);
            _amountText.text = newBet.ToString();
        }

        private void OnPlayClick()
        {
            _audioController.StopMusic();
            _audioController.PlaySound(SoundType.StartGame);

            if (_playerProfile.RemoveCurrency(_playerProfile.CurrentBet))
                _sceneLoader.Load("LevelScene", () => 
                    _audioController.PlayMusic());
            else
                _popupTextService.ShowPopupAs("Not enough money", _popupRectTransform, Color.red,
                    0.3f, 0.3f);
        }

        private void OnReturnClick()
        {
            _audioController.PlaySound(SoundType.ButtonClick);
            Close(() => _menuPanel.Open());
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
    }
}