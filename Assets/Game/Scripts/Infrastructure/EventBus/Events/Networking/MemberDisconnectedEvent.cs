namespace Infrastructure.Networking
{
    public readonly struct MemberDisconnectedEvent
    {
        public readonly ulong SteamId;
        public readonly ulong NetcodeId;

        public MemberDisconnectedEvent(ulong steamId, ulong netcodeId)
        {
            SteamId = steamId;
            NetcodeId = netcodeId;
        }
    }
}