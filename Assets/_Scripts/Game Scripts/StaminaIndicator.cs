using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace _Scripts.Game_Scripts
{
    public class StaminaIndicator : MonoBehaviour
    {
        [SerializeField] private Image _fillImage;
        private StaminaService _staminaService;

        [Inject]
        public void Construct(StaminaService staminaService)
        {
            _staminaService = staminaService;
        }

        private void Update()
        {
            _fillImage.fillAmount = _staminaService.NormalizedStamina;
        }
    }
}