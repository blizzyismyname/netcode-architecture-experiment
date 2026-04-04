using Unity.Collections;
using Unity.Netcode;

namespace Infrastructure.Networking
{
    public static class NetworkBridgeSyncUtils
    {
        private const string SYNC_BRIDGE_MSG = "SyncBridge";

        public static void SyncNetworkBridge(NetworkBridge bridge, ulong clientId)
        {
            int estimatedSize = 2 + (16 * bridge.SteamToNet.Count) + 2 + (16 * bridge.NetToSteam.Count);

            using var writer = new FastBufferWriter(estimatedSize, Allocator.Temp);

            writer.WriteDictionary(bridge.SteamToNet);
            writer.WriteDictionary(bridge.NetToSteam);

            NetworkManager.Singleton.CustomMessagingManager.SendNamedMessage(
                SYNC_BRIDGE_MSG,
                clientId,
                writer,
                NetworkDelivery.ReliableSequenced
            );
        }

        public static void SyncNetworkBridgeToAll(NetworkBridge bridge)
        {
            foreach (var clientId in NetworkManager.Singleton.ConnectedClientsIds)
            {
                if (clientId == NetworkManager.Singleton.LocalClientId) continue;
                SyncNetworkBridge(bridge, clientId);
            }
        }

        public static void DeserializeBridge(FastBufferReader reader, NetworkBridge networkBridge)
        {
            if (!reader.ReadDictionary(out var steamToNet) || !reader.ReadDictionary(out var netToSteam))
            {
                networkBridge.ClearIds();
                return;
            }

            networkBridge.SetSteamIdToNetCodeId(steamToNet);
            networkBridge.SetNetcodeIdToSteamId(netToSteam);
        }
    }
}