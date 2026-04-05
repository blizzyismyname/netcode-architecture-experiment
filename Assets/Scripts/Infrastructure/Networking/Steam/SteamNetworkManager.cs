using Cysharp.Threading.Tasks;
using Steamworks;
using Steamworks.Data;
using System;
using UnityEngine;

namespace Infrastructure.Networking
{
    public class SteamNetworkManager
    {
        public event Action OnLobbyEntered;

        private SteamLobbyManager _steamLobbyManager;

        public void Initialize()
        {
            RegisterHandlers();
        }

        public async UniTask<Utils.Result> CreateLobbyAsync()
        {
            var lobbyManager = new SteamLobbyManager(null);
            var result = await lobbyManager.SetupLobbyAsync();

            if (result.Success)
            {
                _steamLobbyManager = lobbyManager;
            }

            return result;
        }

        public void KickMember(ulong steamId)
        {
            if (_steamLobbyManager == null) return;

            Debug.Log($"Asking to leave user: {steamId}");
            _steamLobbyManager.KickMemberFromLobby(steamId);
        }

        public void SetLobbyPrivacy(LobbyPrivacy lobbyPrivacy)
        {
            if (_steamLobbyManager == null) return;

            _steamLobbyManager.SetLobbyPrivacy(lobbyPrivacy);
            Debug.Log($"Steam lobby privacy set to: {lobbyPrivacy}");
        }

        public void LeaveLobby()
        {
            _steamLobbyManager.OnLeaveRequested -= OnLeaveRequestedHandler;
            _steamLobbyManager.LeaveLobby();
            _steamLobbyManager.Dispose();
            _steamLobbyManager = null;
        }

        #region Handlers and registration

        private void RegisterHandlers()
        {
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
            if (_steamLobbyManager != null && _steamLobbyManager.LobbyId != lobby.Id)
            {
                lobby.Leave();
                Debug.LogError("You can not join two lobbies at the same time");
                return;
            }

            Debug.Log($"Entered lobby: {lobby.Id}");
            _steamLobbyManager = new SteamLobbyManager(lobby);
            _steamLobbyManager.OnLeaveRequested += OnLeaveRequestedHandler;
            OnLobbyEntered?.Invoke();
        }

        private void OnLeaveRequestedHandler()
        {
            LeaveLobby();
        }

        #endregion

        public SteamId SteamId => SteamClient.SteamId;
        public LobbyPrivacy? LobbyPrivacy => _steamLobbyManager?.LobbyPrivacy;
    }
}