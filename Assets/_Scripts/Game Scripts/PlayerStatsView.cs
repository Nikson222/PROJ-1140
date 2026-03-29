using System;
using System.Globalization;
using _Scripts._Infrastructure;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace _Scripts.Game_Scripts
{
    public class PlayerStatsView : MonoBehaviour
    {
        [SerializeField] private Text _playerBalanceText;
        [SerializeField] private Text _playerMaxCoefficientText;


        private PlayerProfile _playerProfile;

        [Inject]
        private void Construct(PlayerProfile playerProfile)
        {
            _playerProfile = playerProfile;
        }

        private void Start()
        {
            _playerProfile.OnCurrencyChanged += OnCurrencyChanged;

            _playerBalanceText.text = _playerProfile.Currency.ToString();
            _playerMaxCoefficientText.text = _playerProfile.MaxScore.ToString("F2") + "x";
        }

        private void OnCurrencyChanged(int obj)
        {
            _playerBalanceText.text = obj.ToString();
        }

        private void OnDestroy()
        {
            _playerProfile.OnCurrencyChanged -= OnCurrencyChanged;
        }
    }
}