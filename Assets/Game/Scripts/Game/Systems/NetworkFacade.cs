using Infrastructure.Events;
using Infrastructure.Networking;
using UnityEngine;
using VContainer;

namespace Game.Systems
{
    public class NetworkFacade
    {
        [Inject] private NetworkEventBus _eventBus;

        public void RequestMultiPlayerHostStart()
        {
            _eventBus.Publish(new StartHostRequestEvent(NetworkingMode.Multiplayer));
        }

        public void RequestSinglePlayerHostStart()
        {
            _eventBus.Publish(new StartHostRequestEvent(NetworkingMode.Singleplayer));
        }

        /// <summary>
        /// Development only method
        /// </summary>
        public void RequestClientStart()
        {
            _eventBus.Publish(new StartClientRequestEvent());
        }
    }
}
