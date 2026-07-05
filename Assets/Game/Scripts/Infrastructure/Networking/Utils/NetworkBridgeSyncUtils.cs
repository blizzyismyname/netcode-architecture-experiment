using Unity.Collections;
using Unity.Netcode;

namespace Infrastructure.Networking
{
    internal static class NetworkBridgeSyncUtils
    {
        public static void SyncNetworkBridge(ulong netcodeId, NetworkBridge bridge)
        {
            int estimatedSize = 2 + (16 * bridge.SteamToNet.Count);

            using var writer = new FastBufferWriter(estimatedSize, Allocator.Temp);

            writer.WriteDictionary(bridge.SteamToNet);

            CustomMessager.SendMessageTo(
                netcodeId,
                Messages.BRIDGE_SYNC,
                writer,
                NetworkDelivery.Reliable
            );
        }

        public static void SyncChange(string messageName, ulong netcodeId, ulong steamId)
        {
            int estimatedSize = sizeof(ulong) * 2;

            using var writer = new FastBufferWriter(estimatedSize, Allocator.Temp);

            writer.WriteKVP(netcodeId, steamId);

            var connectedIds = NetworkManager.Singleton.ConnectedClientsIds;

            foreach (var client in connectedIds)
            {
                if (client != netcodeId && client != 0)
                    CustomMessager.SendMessageTo(
                        client,
                        messageName,
                        writer,
                        NetworkDelivery.Reliable
                    );
            }
        }

        public static void DeserializeBridge(FastBufferReader reader, NetworkBridge networkBridge)
        {
            if (!reader.ReadDictionary(out var steamToNet))
                return;

            networkBridge.SetSteamIdToNetcodeId(steamToNet);
        }
    }
}