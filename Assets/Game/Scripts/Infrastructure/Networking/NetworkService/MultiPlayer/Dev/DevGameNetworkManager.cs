using System;
using Unity.Netcode;

namespace Infrastructure.Networking
{
    internal class DevGameNetworkManager : GameNetworkManager
    {
        public DevGameNetworkManager(NetworkManager networkManager) : base(networkManager) { }
        
        protected override void ApprovalCheck(NetworkManager.ConnectionApprovalRequest request,
            NetworkManager.ConnectionApprovalResponse response)
        {
            if (!_gameLobbyManager.CanJoin)
            {
                RejectConnection(response, "Lobby is full");
                return;
            }

            var clientId = request.ClientNetworkId;

            response.Approved = true;
            response.CreatePlayerObject = false;
            response.Pending = false;

            _connectionDataBuffer.AddConnectionData(clientId, Array.Empty<byte>());

            Console.Log($"Connection approved: netcodeId: {clientId}");
        }
    }
}