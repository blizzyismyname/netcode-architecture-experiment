using UnityEngine.SceneManagement;

namespace Infrastructure.EventBus
{
    public readonly struct SceneLoadCompleteEvent
    {
        public ulong ClientId { get; }
        public string SceneName { get; }
        public LoadSceneMode LoadSceneMode { get; }

        public SceneLoadCompleteEvent(ulong clientId, string sceneName, LoadSceneMode loadSceneMode)
        {
            ClientId = clientId;
            SceneName = sceneName;
            LoadSceneMode = loadSceneMode;
        }
    }
}