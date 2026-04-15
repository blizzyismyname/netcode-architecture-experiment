using Cysharp.Threading.Tasks;

namespace Infrastructure.Networking
{
    public interface INetworkService
    {
        UniTaskVoid StartHostAsync();
        UniTaskVoid StartClientAsync();

        void KickMember(ulong netcodeId);
        void Shutdown();

        ulong GetSteamId(ulong netcodeId);
        ulong GetNetcodeId(ulong steamId);
    }
}