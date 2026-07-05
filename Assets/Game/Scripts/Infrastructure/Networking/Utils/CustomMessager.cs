using Unity.Netcode;

namespace Infrastructure.Networking
{
    internal static class CustomMessager
    {
        public static void SendMessageTo(ulong netcodeId, string message, FastBufferWriter data,
            NetworkDelivery networkDelivery)
        {
            NetworkManager.Singleton.CustomMessagingManager.SendNamedMessage(message, netcodeId, data, networkDelivery);
        }

        public static void RegisterNamedMessageHandler(string name, CustomMessagingManager.HandleNamedMessageDelegate callback)
        {
            NetworkManager.Singleton.CustomMessagingManager.RegisterNamedMessageHandler(name, callback);
        }

        public static void UnregisterNamedMessageHandler(string name)
        {
            NetworkManager.Singleton.CustomMessagingManager.UnregisterNamedMessageHandler(name);
        }
    }
}