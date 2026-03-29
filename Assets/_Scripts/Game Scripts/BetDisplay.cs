using _Scripts._Infrastructure;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace _Scripts.Game_Scripts
{
    public class BetDisplay : MonoBehaviour
    {
        [SerializeField] private Text coefficientText;

        private BetCoefficientService _betCoefficientService;

        [Inject]
        public void Construct(BetCoefficientService betCoefficientService)
        {
            _betCoefficientService = betCoefficientService;
        }

        private void Update()
        {
            coefficientText.text = $"{_betCoefficientService.CurrentCoefficient:F2}" + "x";
        }
    }
}