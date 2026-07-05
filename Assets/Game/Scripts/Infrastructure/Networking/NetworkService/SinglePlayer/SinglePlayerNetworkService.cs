using System;
using Cysharp.Threading.Tasks;
using Infrastructure.EventBus;
using VContainer.Unity;

namespace Infrastructure.Networking
{
    internal class SinglePlayerNetworkService : IInitializable, INetworkService
    {
        private readonly NetworkEventBus _networkEventBus;
        private readonly SinglePlayerGameNetworkManager _gameNetworkManager;

        public SinglePlayerNetworkService(NetworkEventBus networkEventBus, SinglePlayerGameNetworkManager gameNetworkManager)
        {
            _networkEventBus = networkEventBus;
            _gameNetworkManager = gameNetworkManager;
        }

        public void Initialize()
        {
            RegisterHandlers();
        }

        public UniTaskVoid StartHostAsync()
        {
            var placeholderConnectionData = BitConverter.GetBytes(0ul);

            Utils.Result result = _gameNetworkManager.StartHost(placeholderConnectionData);

            if (result.Failed)
            {
                _networkEventBus.Publish(new NetworkErrorEvent(result));
                return new UniTaskVoid();
            }

            _networkEventBus.Publish(new HostStartedEvent());

            return new UniTaskVoid();
        }

        public UniTaskVoid StartClientAsync()
        {
            Console.LogWarning("Client start request ignored: multiplayer features are disabled in single-player mode.");
            return new UniTaskVoid();
        }

        public void KickMember(ulong netcodeId)
        {
            Console.LogWarning($"Kick request for member (Netcode ID: {netcodeId}) ignored: multiplayer features are disabled in single-player mode.");
        }

        public void Shutdown()
        {
            ShutdownHost();
            _networkEventBus.Publish(new ShutdownEvent());
        }

        private void ShutdownHost()
        {
            _gameNetworkManager.ShutdownHost();
        }

        #region Handlers and registration

        private void RegisterHandlers()
        {
            _gameNetworkManager.OnClientDisconnected += OnClientDisconnectedHandler;
        }

        private void OnClientDisconnectedHandler(string reason)
        {
            _networkEventBus.Publish(new NetworkErrorEvent(Utils.Result.Fail(reason)));
        }

        #endregion

        public ulong GetNetcodeId(ulong steamId)
        {
            Console.LogWarning($"Attempted to resolve Netcode ID for Steam ID {steamId}, but Steam integration is disabled in the current environment. Falling back to default ID (0).");
            return 0;
        }

        public ulong GetSteamId(ulong netcodeId)
        {
            Console.LogWarning($"Attempted to resolve Steam ID for Netcode ID {netcodeId}, but Steam integration is disabled in the current environment. Falling back to default ID (0).");
            return 0;
        }

        public void Dispose()
        {
            Shutdown();
        }
    }
}