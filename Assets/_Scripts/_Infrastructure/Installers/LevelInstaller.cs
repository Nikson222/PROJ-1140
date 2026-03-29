using _Scripts.Game_Scripts;
using _Scripts.Game;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;

namespace _Scripts._Infrastructure.Installers
{
    public class LevelInstaller : MonoInstaller
    {
        [SerializeField] private Camera _mainCamera;
        [SerializeField] private AirplaneController _airplaneController;
        
        [Header("Asteroids")]
        [SerializeField] private Asteroid _asteroidPrefab;
        [SerializeField] private AsteroidSpawner _asteroidSpawner;
        [SerializeField] private AsteroidRadarIndicator _asteroidRadarIndicatorPrefab;
        [SerializeField] private RectTransform _innerRadarCircleTransform;

        [Header("Configs")]
        [SerializeField] private AsteroidSettings _asteroidSettings;
        [SerializeField] private StaminaSettings _staminaSettings;
        [SerializeField] private BetCoefficientSettings _betCoefficientSettings;

        [Header("Others")]
        [SerializeField] private GameOverPanel _gameOverPanel;
        [SerializeField] private ShakeService _shakeService;

        public override void InstallBindings()
        {
            Container.BindInstance(_mainCamera).AsSingle();
            Container.BindInstance(_airplaneController).AsSingle();
            BindBetCoefficient();
            
            BindAsteroids();
            BindIndicators();
            BindStamina();
            BindOthersServices();
        }

        private void BindAsteroids()
        {
            Container.BindInstance(_asteroidSettings).AsSingle();

            Container.BindMemoryPool<Asteroid, Asteroid.Pool>()
                .WithInitialSize(3)
                .FromComponentInNewPrefab(_asteroidPrefab)
                .UnderTransformGroup("Asteroids");

            Container.Bind<AsteroidSpawner>()
                .FromComponentInHierarchy()
                .AsSingle();
            
            Container.BindInstance(_innerRadarCircleTransform).WithId("RadarCircle").AsSingle();
        }

        private void BindIndicators()
        {
            Container.BindMemoryPool<AsteroidRadarIndicator, AsteroidRadarIndicator.Pool>()
                .WithInitialSize(3)
                .FromComponentInNewPrefab(_asteroidRadarIndicatorPrefab)
                .UnderTransformGroup("AsteroidIndicators");

            Container.Bind<AsteroidRadarIndicatorService>().AsSingle();
        }

        private void BindStamina()
        {
            Container.BindInstance(_staminaSettings).AsSingle();
            Container.BindInterfacesAndSelfTo<StaminaService>()
                .AsSingle()
                .NonLazy();
        }

        private void BindBetCoefficient()
        {
            Container.BindInstance(_betCoefficientSettings).AsSingle();
            Container.BindInterfacesAndSelfTo<BetCoefficientService>()
                .AsSingle()
                .NonLazy();
        }

        private void BindOthersServices()
        {
            Container.BindInterfacesAndSelfTo<ShakeService>()
                .FromInstance(_shakeService)
                .AsSingle()
                .NonLazy();

            Container.Bind<GameOverPanel>()
                .FromInstance(_gameOverPanel)
                .AsSingle();
            
            Container.BindInterfacesAndSelfTo<ProgressionService>()
                .AsSingle();
        }

    }
}
