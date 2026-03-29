using DG.Tweening;
using UnityEngine;

namespace _Scripts.Game
{
    public class ShakeService : MonoBehaviour
    {
        [SerializeField] private Camera _mainCamera;
        [SerializeField] private float _shakeDuration = 0.2f;
        [SerializeField] private float _shakeStrength = 0.3f;
        [SerializeField] private int _vibrationFrequency = 20;

        private Vector3 _originalPosition;

        private void Awake()
        {
            if (_mainCamera == null)
                _mainCamera = Camera.main;

            if (_mainCamera != null)
                _originalPosition = _mainCamera.transform.position;
        }
        
        public void ShakeCamera(bool vibrate = true)
        {
            if (_mainCamera != null)
            {
                _mainCamera.transform.DOShakePosition(
                    duration: _shakeDuration,
                    strength: _shakeStrength,
                    vibrato: _vibrationFrequency,
                    randomness: 90,
                    snapping: false,
                    fadeOut: true
                ).OnComplete(() =>
                {
                    _mainCamera.transform.position = _originalPosition;
                });
            }
        }
    }
}