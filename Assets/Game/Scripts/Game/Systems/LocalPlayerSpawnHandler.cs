using Game.Events;
using Game.Factories;
using UnityEngine;
using VContainer.Unity;

namespace Game.Systems
{
    //TODO: make monobehaviour
    public class LocalPlayerSpawnHandler : IInitializable
    {
        private readonly GameEventBus _gameEventBus;
        private readonly Transform _uiParent;
        private readonly Transform _systemsParent;
        private readonly UiPrefabsConfig _uiPrefabsConfig;

        public LocalPlayerSpawnHandler(GameEventBus gameEventBus, Transform uiParent, Transform systemsParent, UiPrefabsConfig uiPrefabsConfig)
        {
            _gameEventBus = gameEventBus;
            _uiParent = uiParent;
            _systemsParent = systemsParent;
            _uiPrefabsConfig = uiPrefabsConfig;
        }
        
        public void Initialize()
        {
            RegisterHandlers();
        }

        private void RegisterHandlers()
        {
            _gameEventBus.Subscribe<LocalPlayerSpawnEvent>(HandleLocalPlayerSpawnEvent);
        }
        
        private void HandleLocalPlayerSpawnEvent(LocalPlayerSpawnEvent ctx)
        {
            
        }
    }
}