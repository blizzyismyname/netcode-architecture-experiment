using UnityEngine.SceneManagement;
using UnityEngine;

namespace Infrastructure.EventBus
{
    public readonly struct SceneLoadStartEvent
    {
        public readonly ulong ClientId { get; }
        public readonly string SceneName { get; }
        public readonly LoadSceneMode LoadSceneMode { get; }
        public readonly AsyncOperation AsyncOperation { get; }

        public SceneLoadStartEvent(ulong clientId, string sceneName, LoadSceneMode loadSceneMode, AsyncOperation asyncOperation)
        {
            ClientId = clientId;
            SceneName = sceneName;
            LoadSceneMode = loadSceneMode;
            AsyncOperation = asyncOperation;
        }
    }
}