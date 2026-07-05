using Unity.Netcode;

namespace Infrastructure.Networking
{
    internal class SinglePlayerGameNetworkManager : GameNetworkManager
    {
        public SinglePlayerGameNetworkManager(NetworkManager networkManager) :  base(networkManager)
        {
        }

        public override void Initialize()
        {
            _networkManager.NetworkConfig.ConnectionApproval = false;
        }

        public override Utils.Result StartClient(byte[] _ = null)
        {
            return Utils.Result.Fail("Can not start client in singleplayer mode");
        }

        public override void DisconnectClient(ulong netcodeId, string _)
        {
            Console.LogWarning($"Kick request for member (Netcode ID: {netcodeId}) ignored: multiplayer features are disabled in single-player mode.");
        }

        public override void ShutdownClient()
        {

        }
    }
}