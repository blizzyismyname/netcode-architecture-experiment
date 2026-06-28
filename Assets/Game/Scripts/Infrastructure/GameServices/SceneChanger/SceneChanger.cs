using Infrastructure.Events;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer.Unity;

namespace Infrastructure.GameServices
{
    public class SceneChanger : IInitializable
    {
        private NetworkManager _networkManager;
        private SceneChangerEventBus _sceneChangerEventBus;

        public SceneChanger(NetworkManager networkManager)
        {
            _networkManager = networkManager;
        }

        public void Initialize()
        {
            RegisterHandlers();
        }

        public void ChangeScene(string sceneName)
        {
            Console.LogInfo($"Changing scene to '{sceneName}'");
            
            _networkManager.SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        }

        private void RegisterHandlers()
        {
            _networkManager.SceneManager.OnLoad += OnLoadHandler;
            _networkManager.SceneManager.OnLoadComplete += OnLoadCompleteHandler;
        }

        private void OnLoadHandler(ulong clientId, string sceneName, LoadSceneMode loadSceneMode, AsyncOperation asyncOperation)
        {
            _sceneChangerEventBus.Publish(new SceneLoadStartEvent(clientId, sceneName, loadSceneMode, asyncOperation));
        }

        private void OnLoadCompleteHandler(ulong clientId, string sceneName, LoadSceneMode loadSceneMode)
        {
            Console.LogInfo($"Scene '{sceneName}' has been loaded");
            
            _sceneChangerEventBus.Publish(new SceneLoadCompleteEvent(clientId, sceneName, loadSceneMode));
        }
    }
}