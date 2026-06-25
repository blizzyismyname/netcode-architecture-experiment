using Unity.Collections;
using Unity.Netcode;

namespace Infrastructure.Networking
{
    internal static class NetworkBridgeSyncUtils
    {
        public const string SYNC_BRIDGE_MSG = "SyncBridge";

        public static void SyncNetworkBridgeToAll(GameNetworkManager gameNetworkManager, NetworkBridge bridge)
        {
            int estimatedSize = 2 + (16 * bridge.SteamToNet.Count) + 2 + (16 * bridge.NetToSteam.Count);

            using var writer = new FastBufferWriter(estimatedSize, Allocator.Temp);

            writer.WriteDictionary(bridge.SteamToNet);
            writer.WriteDictionary(bridge.NetToSteam);

            gameNetworkManager.BroadcastMessage(
                SYNC_BRIDGE_MSG,
                writer,
                NetworkDelivery.ReliableSequenced
            );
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