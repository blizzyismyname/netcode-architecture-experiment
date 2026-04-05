using Steamworks;
using Steamworks.Data;
using System;
using UnityEngine;
using Cysharp.Threading.Tasks;

namespace Infrastructure.Networking
{
    public class SteamLobbyManager : IDisposable
    {
        public event Action OnLeaveRequested;

        private Lobby? _lobby;
        private LobbyPrivacy _lobbyPrivacy;

        public SteamLobbyManager(Lobby? lobby)
        {
            _lobby = lobby;
        }

        public void Initialize()
        {
            RegisterHandlers();
        }

        public async UniTask<Utils.Result> SetupLobbyAsync()
        {
            if (_lobby != null)
            {
                Debug.LogError("You are alredy in lobby, can not create while in another lobby");
                return Utils.Result.Fail("Could not start lobby: You are alredy in lobby, can not create while in another lobby");
            }

            try
            {
                var lobby = await SteamMatchmaking.CreateLobbyAsync();

                if (lobby.HasValue)
                {
                    _lobby = lobby;
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Steam lobby setup error: {e.Message}");
                return Utils.Result.Fail("Could not start host: " + e.Message);
            }

            return Utils.Result.Ok();
        }

        public void SetLobbyPrivacy(LobbyPrivacy lobbyPrivacy)
        {
            if (!IsOwner) return;

            switch (lobbyPrivacy)
            {
                case LobbyPrivacy.Private:
                    _lobby?.SetPrivate();
                    _lobby?.SetJoinable(false); 
                    break;
                case LobbyPrivacy.FriendsOnly:
                    _lobby?.SetFriendsOnly();
                    _lobby?.SetJoinable(true);
                    break;
            }
            _lobbyPrivacy = lobbyPrivacy;

            Debug.Log($"Lobby privacy set to: {lobbyPrivacy}");
        }


        /// <summary>
        /// Sends kick message to target client
        /// </summary>
        /// <param name="steamId"> Target client id </param>
        public void KickMemberFromLobby(ulong steamId)
        {
            if (!IsOwner) return;
            _lobby?.SetData($"user_{steamId}", "command:kick");
        }

        public void LeaveLobby()
        {
            _lobby?.Leave();
        }

        private void RegisterHandlers()
        {
            SteamMatchmaking.OnLobbyDataChanged += OnLobbyDataChangedHandler;
        }

        private void OnLobbyDataChangedHandler(Lobby lobby)
        {
            if (lobby.Id != _lobby?.Id) return;

            if (_lobby?.GetData($"user_{SteamClient.SteamId}") == "command:kick")
            {
                Debug.Log("Host asked to leave the lobby, leaving...");
                OnLeaveRequested?.Invoke();
            }
        }

        public void Dispose()
        {
            SteamMatchmaking.OnLobbyDataChanged -= OnLobbyDataChangedHandler;
        }

        public bool IsOwner => _lobby?.Owner.Id == SteamClient.SteamId;
        public ulong LobbyId => _lobby.Value.Id;
        public LobbyPrivacy LobbyPrivacy => _lobbyPrivacy;
    }
}
