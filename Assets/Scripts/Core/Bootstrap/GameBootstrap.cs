using Arcane.Core.Services;
using UnityEngine;

namespace Arcane.Core.Bootstrap
{
    /// <summary>
    /// Entry point loaded first in the build order.
    /// Initialises services and transitions to the Main Menu scene.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        [Header("Scene Names")]
        [SerializeField] private string _mainMenuScene = "MainMenu";

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            InitialiseServices();
        }

        private void InitialiseServices()
        {
            // Order matters – lower-level services first.
            ServiceLocator.Register<IAnalyticsService>(new UnityAnalyticsService());
            ServiceLocator.Register<IBackendService>(new PlayFabBackendService());
            ServiceLocator.Register<IAudioService>(new AudioService());
        }

        private void Start()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(_mainMenuScene);
        }
    }
}
