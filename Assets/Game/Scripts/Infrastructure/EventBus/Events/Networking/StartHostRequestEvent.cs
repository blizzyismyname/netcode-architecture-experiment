using Infrastructure.Networking;

namespace Infrastructure.Events
{
    public readonly struct StartHostRequestEvent
    {
        public readonly NetworkingMode NetworkingMode;

        public StartHostRequestEvent(NetworkingMode networkingMode)
        {
            NetworkingMode = networkingMode;
        }
    }
}