using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace _Scripts.Game_Scripts
{
    public class AsteroidRadarIndicator : MonoBehaviour
    {
        [SerializeField] private float _blinkDuration = 0.5f;
        [SerializeField] private RectTransform _rectTransform;
        [SerializeField] private float _rotationAngleOffset = 0f;
        [SerializeField] private bool _useDynamicScaling = false;
        [SerializeField] private float _referenceWidth = 1920f;
        
        private float _timer;
        private Image _image;

        public RectTransform RectTransform => _rectTransform;
        public float RotationAngleOffset => _rotationAngleOffset;
        
        private void Awake()
        {
            _image = GetComponent<Image>();
            _rectTransform = GetComponent<RectTransform>();
        }
        
        private void Start()
        {
            if (_useDynamicScaling)
            {
                float scaleFactor = Screen.width / _referenceWidth;
                _rectTransform.localScale = new Vector3(scaleFactor, scaleFactor, 1f);
            }
        }

        private void OnEnable()
        {
            _timer = 0f;
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            float alpha = Mathf.Abs(Mathf.Sin(_timer * Mathf.PI / _blinkDuration));
            Color col = _image.color;
            col.a = alpha;
            _image.color = col;
        }

        public class Pool : MemoryPool<AsteroidRadarIndicator>
        {
            protected override void OnCreated(AsteroidRadarIndicator item)
            {
                base.OnCreated(item);
                item.gameObject.SetActive(false);
            }

            protected override void OnSpawned(AsteroidRadarIndicator item)
            {
                item.gameObject.SetActive(true);
            }

            protected override void OnDespawned(AsteroidRadarIndicator item)
            {
                item.gameObject.SetActive(false);
            }
        }
    }
}
