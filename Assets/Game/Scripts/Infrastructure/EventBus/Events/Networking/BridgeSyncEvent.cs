namespace Infrastructure.Networking
{
    public readonly struct BridgeSyncEvent
    {
        public readonly NetworkBridge NewNetworkBridge;

        public BridgeSyncEvent(NetworkBridge newNetworkBridge)
        {
            NewNetworkBridge = newNetworkBridge;
        }
    }
}