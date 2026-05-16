using Cysharp.Threading.Tasks;
using System;

namespace Infrastructure.Networking
{
    public interface INetworkService : IDisposable
    {
        UniTaskVoid StartHostAsync();
        UniTaskVoid StartClientAsync();

        void KickMember(ulong netcodeId);
        void Shutdown();

        ulong GetSteamId(ulong netcodeId);
        ulong GetNetcodeId(ulong steamId);
    }
}