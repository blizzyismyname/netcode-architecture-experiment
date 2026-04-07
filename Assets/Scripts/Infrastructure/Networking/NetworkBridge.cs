using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Infrastructure.Networking
{
    public class NetworkBridge
    {
        private Dictionary<ulong, ulong> _steamIdToNetCodeId = new Dictionary<ulong, ulong>();
        private Dictionary<ulong, ulong> _netcodeIdToSteamId = new Dictionary<ulong, ulong>();

        public void RegisterIds(ulong steamId, ulong netId)
        {
            _steamIdToNetCodeId[steamId] = netId;
            _netcodeIdToSteamId[netId] = steamId;
        }

        /// <summary>
        /// Unregisters any found id in any dictionarry
        /// </summary>
        /// <param name="id"> Any player id </param>
        public void UnregisterIds(ulong id)
        {
            if (_netcodeIdToSteamId.TryGetValue(id, out ulong steamId))
            {
                _netcodeIdToSteamId.Remove(id);
                _steamIdToNetCodeId.Remove(steamId);
                return;
            }

            if (_steamIdToNetCodeId.TryGetValue(id, out ulong netcodeId))
            {
                _steamIdToNetCodeId.Remove(id);
                _netcodeIdToSteamId.Remove(netcodeId);
                return;
            }

            Debug.LogError("No id match found in registries");
        }

        public ulong GetSteamId(ulong netcodeId)
        {
            if (_netcodeIdToSteamId.TryGetValue(netcodeId, out ulong steamId))
            {
                return steamId;
            }
            Debug.LogError("No netcode id match found");
            return 0;
        }

        public ulong GetNetcodeId(ulong steamId)
        {
            if (_steamIdToNetCodeId.TryGetValue(steamId, out ulong netcodeId))
            {
                return netcodeId;
            }
            Debug.LogError("No steam id match found");
            return 0;
        }

        public void ClearIds()
        {
            _steamIdToNetCodeId = new Dictionary<ulong, ulong>();
            _netcodeIdToSteamId = new Dictionary<ulong, ulong>();
        }

        public void SetSteamIdToNetCodeId(Dictionary<ulong, ulong> dict)
        {
            _steamIdToNetCodeId = dict;
        }

        public void SetNetcodeIdToSteamId(Dictionary<ulong, ulong> dict)
        {
            _netcodeIdToSteamId = dict;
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