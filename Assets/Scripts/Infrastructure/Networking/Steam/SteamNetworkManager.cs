using Cysharp.Threading.Tasks;
using Steamworks;
using Steamworks.Data;
using System;
using UnityEngine;
using VContainer.Unity;

namespace Infrastructure.Networking
{
    public class SteamNetworkManager : IInitializable
    {
        public event Action OnLobbyEntered;
        public event Action OnLobbyLeaveRequested;
        public event Action OnLobbyLeft;

        private Lobby? _lobby;
        private LobbyPrivacy _lobbyPrivacy;

        public void Initialize()
        {
            RegisterHandlers();
        }

        public async UniTask<Utils.Result> CreateLobbyAsync()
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

        public void KickMember(ulong steamId)
        {
            if (!IsOwner) return;
            Debug.Log($"Asking to leave user: {steamId}");
            _lobby?.SetData($"user_{steamId}", "command:kick");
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

        public void LeaveLobby()
        {
            Debug.Log("Leaving current lobby");
            _lobby?.Leave();
            OnLobbyLeft?.Invoke();
        }

        #region Handlers and registration

        private void RegisterHandlers()
        {
            SteamMatchmaking.OnLobbyDataChanged += OnLobbyDataChangedHandler;

            SteamFriends.OnGameLobbyJoinRequested += OnLobbyJoinRequestedHandler;
            SteamMatchmaking.OnLobbyEntered += OnLobbyEnteredHandler;
        }

        private void OnLobbyJoinRequestedHandler(Lobby lobby, SteamId steamId)
        {
            try
            {
                lobby.Join();
            }
            catch (Exception e)
            {
                Debug.LogError("Could not join lobby: " + e.Message);
                return;
            }
        }

        private void OnLobbyEnteredHandler(Lobby lobby)
        {
            if (_lobby.HasValue && LobbyId != lobby.Id)
            {
                lobby.Leave();
                Debug.LogError("You can not join two lobbies at the same time");
                return;
            }

            Debug.Log($"Entered lobby: {lobby.Id}");
            _lobby = lobby;
            OnLobbyEntered?.Invoke();
        }

        private void OnLobbyDataChangedHandler(Lobby lobby)
        {
            if (lobby.Id != _lobby?.Id) return;

            if (_lobby?.GetData($"user_{SteamClient.SteamId}") == "command:kick")
            {
                Debug.Log("Host asked to leave the lobby, leaving...");
                OnLobbyLeaveRequested?.Invoke();
                LeaveLobby();
            }
        }

        #endregion

        public SteamId SteamId => SteamClient.SteamId;
        public bool IsOwner => _lobby?.Owner.Id == SteamClient.SteamId;
        public ulong LobbyId => _lobby.Value.Id;
        public LobbyPrivacy LobbyPrivacy => _lobbyPrivacy;
    }
}