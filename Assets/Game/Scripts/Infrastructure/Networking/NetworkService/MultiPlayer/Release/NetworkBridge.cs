using System.Collections.Generic;
using System.Linq;

namespace Infrastructure.Networking
{
    internal class NetworkBridge
    {
        private Dictionary<ulong, ulong> _steamIdToNetCodeId = new Dictionary<ulong, ulong>();
        private Dictionary<ulong, ulong> _netcodeIdToSteamId = new Dictionary<ulong, ulong>();

        public void RegisterIds(ulong steamId, ulong netId)
        {
            _steamIdToNetCodeId[steamId] = netId;
            _netcodeIdToSteamId[netId] = steamId;
        }

        public void UnregisterIdsUsingSteamId(ulong id)
        {
            if (_steamIdToNetCodeId.TryGetValue(id, out ulong netcodeId))
            {
                _steamIdToNetCodeId.Remove(id);
                _netcodeIdToSteamId.Remove(netcodeId);
                return;
            }
            Console.LogError("No id match found in registries");
        }

        public void UnregisterIdsUsingNetcodeId(ulong id)
        {
            if (_netcodeIdToSteamId.TryGetValue(id, out ulong steamId))
            {
                _netcodeIdToSteamId.Remove(id);
                _steamIdToNetCodeId.Remove(steamId);
                return;
            }
            Console.LogError("No id match found in registries");
        }

        public ulong GetSteamId(ulong netcodeId)
        {
            if (_netcodeIdToSteamId.TryGetValue(netcodeId, out ulong steamId))
            {
                return steamId;
            }
            Console.LogError("No netcode id match found");
            return 0;
        }

        public ulong GetNetcodeId(ulong steamId)
        {
            if (_steamIdToNetCodeId.TryGetValue(steamId, out ulong netcodeId))
            {
                return netcodeId;
            }
            Console.LogError("No steam id match found");
            return 0;
        }

        public void ClearIds()
        {
            _steamIdToNetCodeId = new Dictionary<ulong, ulong>();
            _netcodeIdToSteamId = new Dictionary<ulong, ulong>();
        }

        public void SetSteamIdToNetcodeId(Dictionary<ulong, ulong> dict)
        {
            _steamIdToNetCodeId = dict;
            _netcodeIdToSteamId = dict.ToDictionary(kvp => kvp.Value, kvp => kvp.Key);
        }

        public void SetNetcodeIdToSteamId(Dictionary<ulong, ulong> dict)
        {
            _netcodeIdToSteamId = dict;
            _steamIdToNetCodeId = dict.ToDictionary(kvp => kvp.Value, kvp => kvp.Key);
        }

        public IReadOnlyDictionary<ulong, ulong> SteamToNet => _steamIdToNetCodeId;
        public IReadOnlyDictionary<ulong, ulong> NetToSteam => _netcodeIdToSteamId;

        public override string ToString()
        {
            var entries = _steamIdToNetCodeId.Select(kvp => $"steamID: {kvp.Key}, netcodeID: {kvp.Value}");
            return $"{string.Join("\n", entries)}";
        }
    }
}