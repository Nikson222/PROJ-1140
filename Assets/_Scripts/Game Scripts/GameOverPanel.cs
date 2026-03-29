using System;
using _Scripts._Infrastructure;
using _Scripts._Infrastructure.Configs;
using _Scripts._Infrastructure.SceneManagement;
using _Scripts._Infrastructure.Services;
using _Scripts.Data;
using _Scripts.Game_Scripts;
using _Scripts.Game;
using _Scripts.Game.Services;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;

public class GameOverPanel : MonoBehaviour
{
    [Header("GameOverPanel")] [SerializeField]
    private Button _applyButton;

    [SerializeField] private RectTransform _gameOverRectTransform;
    [SerializeField] private Text _winText;
    [SerializeField] private Text _multiplierText;

    [Header("AdPanel")] [SerializeField] private GameObject _startPanel;
    [SerializeField] private GameObject _endPanel;
    [SerializeField] private Button _declineADButton;
    [SerializeField] private Button _menuButtonAfterAD;
    [SerializeField] private RectTransform _adBonusRect;
    [SerializeField] private Text _winAmountTextAfterAD;

    private PlayerProfile _playerProfile;
    private ScoreCounter _scoreCounter;
    private SceneLoader _sceneLoader;
    private AudioService _audioController;
    private BetCoefficientService _betCoefficientService;

    private Vector3 _startScale;
    private int _winAmount = 0;
    private bool _isRewarded = false;

    [Inject]
    private void Construct(PlayerProfile playerProfile, ScoreCounter scoreCounter, SceneLoader sceneLoader,
        AudioService audioController, BetCoefficientService betCoefficientService)
    {
        _playerProfile = playerProfile;
        _scoreCounter = scoreCounter;
        _sceneLoader = sceneLoader;
        _audioController = audioController;
        _betCoefficientService = betCoefficientService;
    }

    private void Start()
    {
        _startScale = _gameOverRectTransform.localScale;
        _applyButton.onClick.AddListener(OnClickApply);
        _declineADButton.onClick.AddListener(LoadMenu);
        _menuButtonAfterAD.onClick.AddListener(() => 
            { _audioController.PlaySound(SoundType.ButtonClick); });
        _menuButtonAfterAD.onClick.AddListener(LoadMenu);
        gameObject.SetActive(false);
    }

    public void Open()
    {
        gameObject.SetActive(true);
        _gameOverRectTransform.gameObject.SetActive(true);
        _adBonusRect.gameObject.SetActive(false);

        _gameOverRectTransform.localScale = Vector3.zero;
        _gameOverRectTransform.DOScale(_startScale, 0.1f).SetEase(Ease.Linear);

        _winAmount = (int)(_playerProfile.CurrentBet * _betCoefficientService.CurrentCoefficient);
        _winText.text = $"{_winAmount}";
        _multiplierText.text = _betCoefficientService.CurrentCoefficient.ToString("F2") + "x";
        _playerProfile.AddCurrency(_winAmount, 1f);
    }

    private void OnRewardedAds()
    {
        if (!_isRewarded)
        {
            _isRewarded = true;
            int additionalWin = _winAmount;
            _playerProfile.AddCurrency(additionalWin, 1f);
            _winAmount *= 2;
            _winAmountTextAfterAD.text = $"{_winAmount}";
        }

        _audioController.PlaySound(SoundType.ButtonClick);


        _startPanel.SetActive(false);
        _endPanel.SetActive(true);
        _menuButtonAfterAD.gameObject.SetActive(true);
    }

    private void OnClickApply()
    {
        _audioController.PlaySound(SoundType.ButtonClick);
        _playerProfile.SetMaxScore(_scoreCounter.Score);


        LoadMenu();
    }

    private void LoadMenu()
    {
        _sceneLoader.Load("WhiteMenu", () =>
        {
            _audioController.PlayMusic();
            _scoreCounter.Reset();
        });
        _audioController.StopMusic();
    }

    private void ShowAdMenu()
    {
        _gameOverRectTransform.DOScale(Vector3.zero, 0.1f).SetEase(Ease.Linear)
            .OnComplete(() => _gameOverRectTransform.gameObject.SetActive(false));

        _adBonusRect.localScale = Vector3.zero;
        _adBonusRect.gameObject.SetActive(true);
        _adBonusRect.DOScale(_startScale, 0.1f).SetEase(Ease.Linear);

        _startPanel.SetActive(true);
        _endPanel.SetActive(false);
        _menuButtonAfterAD.gameObject.SetActive(false);
    }
}