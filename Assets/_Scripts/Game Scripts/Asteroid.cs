using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace _Scripts.Game_Scripts
{
    public class Asteroid : MonoBehaviour
    {
        private Vector2 _direction;
        private float _speed;
        
        private Vector2 _startLocalScale;
        [SerializeField] private List<TrailRenderer> _myTrails = new List<TrailRenderer>();
        
        [Header("Random Jitter Settings")]
        [SerializeField] private float oscillationAmplitude = 0.5f;
        [SerializeField] private float randomOffsetChangeInterval = 0.5f;
        private float currentRandomOffset = 0f;
        private float targetRandomOffset = 0f;
        private float randomOffsetTimer = 0f;

        private void Awake()
        {
            _startLocalScale = transform.localScale;
        }

        public void Initialize(Vector2 direction, float speed, float size)
        {
            _direction = direction.normalized;
            _speed = speed;
            transform.localScale = _startLocalScale * size;
        }

        private void Update()
        {
            Vector2 baseMovement = _direction * _speed;
            Vector2 perpendicular = new Vector2(-_direction.y, _direction.x);

            randomOffsetTimer += Time.deltaTime;
            if(randomOffsetTimer >= randomOffsetChangeInterval)
            {
                targetRandomOffset = Random.Range(-oscillationAmplitude, oscillationAmplitude);
                randomOffsetTimer = 0f;
            }
            currentRandomOffset = Mathf.MoveTowards(currentRandomOffset, targetRandomOffset, Time.deltaTime * (oscillationAmplitude / randomOffsetChangeInterval));
            
            Vector2 offset = perpendicular * currentRandomOffset;
            
            transform.position += (Vector3)((baseMovement + offset) * Time.deltaTime);
        }
        
        public class Pool : MemoryPool<Asteroid>
        {
            protected override void OnCreated(Asteroid item)
            {
                base.OnCreated(item);
                item.gameObject.SetActive(false);
            }

            protected override void OnSpawned(Asteroid item)
            {
                item.gameObject.SetActive(true);
            }
            protected override void OnDespawned(Asteroid item)
            {
                item.gameObject.SetActive(false);

                foreach (var trail in item._myTrails)
                {
                    trail.Clear();
                }
            }
        }
    }
}
