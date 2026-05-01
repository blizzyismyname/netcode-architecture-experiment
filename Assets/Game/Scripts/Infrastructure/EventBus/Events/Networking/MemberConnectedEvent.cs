namespace Infrastructure.Networking
{
    public readonly struct MemberConnectedEvent
    {
        public readonly ulong SteamId;
        public readonly ulong NetcodeId;

        public MemberConnectedEvent(ulong steamId, ulong netcodeId)
        {
            SteamId = steamId;
            NetcodeId = netcodeId;
        }
    }
}