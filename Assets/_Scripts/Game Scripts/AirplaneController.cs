using UnityEngine;
using Zenject;

namespace _Scripts.Game_Scripts
{
    public class AirplaneController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _verticalSpeed = 3f;

        [Header("Rotation")]
        [SerializeField] private float _rotationSpeed = 5f;
        [SerializeField] private float _maxRotationAngle = 30f;
        [SerializeField] private float _initialAngle = 0f;

        [Header("Wind Effect")]
        [SerializeField] private float _windChangeSpeed = 0.2f;
        [SerializeField] private float _windApproachSpeed = 5f;
        [SerializeField] private float _minWindApproachSpeed = 1f;
        [SerializeField] private float _windRotationFactor = 1f;
        [SerializeField] private float _windRotationSpeed = 1f;
        [SerializeField] private float _windMovementMultiplier = 3f;

        [Header("Wind Target Settings")]
        [SerializeField] private float _windTargetRadius = 0.2f;
        [SerializeField] private float _windMinTargetRadius = 0.1f;
        [SerializeField] private float _windTargetThreshold = 0.05f;
        [SerializeField] private float _windTargetChangeInterval = 2f;

        [Header("Braking Settings")]
        [SerializeField] private float _brakeThreshold = 0.1f;
        [SerializeField] private float _rotationBrakeThreshold = 1f;
        [SerializeField] private float _brakingSpeed = 2f;

        [Header("Screen Boundaries")]
        [SerializeField] private Vector2 _screenOffset = new Vector2(0.1f, 0.1f);

        [Header("Game Over Fall Settings")]
        [SerializeField] private float _fallAcceleration = 9.81f;
        [SerializeField] private float _maxFallSpeed = 20f;
        [SerializeField] private float _fallTargetAngle = -90f;
        private float _fallSpeed = 0f;

        private Vector2 _currentWind;
        private Vector2 _windTarget;
        private Vector2 _velocity;
        private bool _isWindModeActive = false;
        private float _windTargetTimer = 0f;
        
        private bool _isGameOver = false;

        private StaminaService _staminaService;
        public float Stamina => _staminaService.CurrentStamina;
        public bool IsGameOver => _isGameOver;

        [Inject]
        public void Construct(StaminaService staminaService)
        {
            _staminaService = staminaService;
        }
        
        private void Start()
        {
            ChooseNewWindTarget();
            _currentWind = _windTarget;
        }

        private void Update()
        {
            if (_isGameOver)
            {
                HandleGameOverFall();
                ClampPositionHorizontally();
                return;
            }

            bool isControlActive = Input.GetMouseButton(0) && _staminaService.CurrentStamina > 0 && !_isGameOver;
            
            if (isControlActive)
            {
                _isWindModeActive = false;
                ResetWindTarget();
            }

            Vector2 wind = GetWindVector();

            if (isControlActive && !_isGameOver)
            {
                HandleUserControl();
                HandleRotationUserControl();
            }
            else
            {
                if (!_isWindModeActive)
                {
                    HandleBraking();
                    float angleDiff = Quaternion.Angle(transform.rotation, Quaternion.Euler(0f, 0f, _initialAngle));
                    if (_velocity.magnitude <= _brakeThreshold && angleDiff <= _rotationBrakeThreshold)
                    {
                        _isWindModeActive = true;
                    }
                }

                if (_isWindModeActive)
                {
                    HandleWindMovement(wind);
                    HandleRotationWind(wind);
                }
            }

            ClampPosition();
        }

        public void StopMovement() => _isGameOver = true;
        
        private void HandleUserControl()
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = transform.position.z;
            Vector2 direction = mousePos - transform.position;
            _velocity = direction.normalized * _moveSpeed;
            transform.position += (Vector3)_velocity * Time.deltaTime;
        }

        private void HandleRotationUserControl()
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            _velocity.y = mousePos.y > 0 ? _verticalSpeed : -_verticalSpeed;
            float computedAngle = (_velocity.y / _verticalSpeed) * _maxRotationAngle;
            float finalAngle = _initialAngle + computedAngle;
            Quaternion targetRotation = Quaternion.Euler(0f, 0f, finalAngle);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * _rotationSpeed);
        }

        private void HandleBraking()
        {
            _velocity = Vector2.Lerp(_velocity, Vector2.zero, Time.deltaTime * _brakingSpeed);
            transform.position += (Vector3)_velocity * Time.deltaTime;
            Quaternion targetRotation = Quaternion.Euler(0f, 0f, _initialAngle);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * _rotationSpeed);
        }

        private void HandleWindMovement(Vector2 wind)
        {
            if (wind.sqrMagnitude > 0.001f)
            {
                Vector2 windDir = wind.normalized;
                transform.position += (Vector3)(windDir * _windMovementMultiplier) * Time.deltaTime;
            }
        }

        private void HandleRotationWind(Vector2 wind)
        {
            float normalizedVertical = Mathf.Clamp(wind.y / _windTargetRadius, -1f, 1f);
            float computedAngle = normalizedVertical * _maxRotationAngle;
            float targetAngle = _initialAngle + computedAngle;
            targetAngle = Mathf.Clamp(targetAngle, _initialAngle - _maxRotationAngle, _initialAngle + _maxRotationAngle);
            Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * _windRotationSpeed);
        }

        private Vector2 GetWindVector()
        {
            float distance = Vector2.Distance(_currentWind, _windTarget);
            float dynamicSpeed = _windApproachSpeed * Mathf.Clamp01(distance / _windTargetRadius);
            dynamicSpeed = Mathf.Max(dynamicSpeed, _minWindApproachSpeed);
            _currentWind = Vector2.Lerp(_currentWind, _windTarget, Time.deltaTime * dynamicSpeed);

            if (Vector2.Distance(_currentWind, _windTarget) < _windTargetThreshold || _windTargetTimer <= 0)
            {
                ChooseNewWindTarget();
                _windTargetTimer = _windTargetChangeInterval;
            }

            if (_windTargetTimer > 0)
                _windTargetTimer -= Time.deltaTime;
            return _currentWind;
        }

        private void ChooseNewWindTarget()
        {
            float randomRadius = Random.Range(_windMinTargetRadius, _windTargetRadius);
            float randomAngle = Random.Range(0f, Mathf.PI * 2f);
            _windTarget = new Vector2(randomRadius * Mathf.Cos(randomAngle), randomRadius * Mathf.Sin(randomAngle));
        }

        private void ResetWindTarget()
        {
            _currentWind = Vector2.zero;
            if (_velocity != Vector2.zero)
                _windTarget = _velocity.normalized * _windTargetRadius;
            else
                ChooseNewWindTarget();
            _windTargetTimer = _windTargetChangeInterval;
        }

        private void ClampPosition()
        {
            Vector3 pos = transform.position;
            Vector3 vp = Camera.main.WorldToViewportPoint(pos);
            vp.x = Mathf.Clamp(vp.x, _screenOffset.x, 1f - _screenOffset.x);
            vp.y = Mathf.Clamp(vp.y, _screenOffset.y, 1f - _screenOffset.y);
            pos = Camera.main.ViewportToWorldPoint(vp);
            transform.position = pos;
        }
        
        private void ClampPositionHorizontally()
        {
            Vector3 pos = transform.position;
            Vector3 vp = Camera.main.WorldToViewportPoint(pos);
            vp.x = Mathf.Clamp(vp.x, _screenOffset.x, 1f - _screenOffset.x);
            pos = Camera.main.ViewportToWorldPoint(vp);
            transform.position = new Vector3(pos.x, transform.position.y, pos.z);
        }
        
        private void HandleGameOverFall()
        {
            _fallSpeed = Mathf.Min(_fallSpeed + _fallAcceleration * Time.deltaTime, _maxFallSpeed);
            transform.position += Vector3.down * _fallSpeed * Time.deltaTime;
            
            Quaternion targetRotation = Quaternion.Euler(0f, 0f, _fallTargetAngle);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * _rotationSpeed);
        }
    }
}
