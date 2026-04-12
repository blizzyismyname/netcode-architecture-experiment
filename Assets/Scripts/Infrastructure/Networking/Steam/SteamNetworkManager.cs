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
        public event Action<Lobby> OnLobbyEntered;

        private Lobby? _lobby;

        public void Initialize()
        {
            RegisterHandlers();
        }

        public async UniTask<Utils.Result> CreateLobbyAsync()
        {
            if (_lobby.HasValue)
            {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                Debug.LogError("You are alredy in lobby, can not create while in another lobby");
#endif
                return Utils.Result.Fail("Could not start lobby: You are alredy in lobby, can not create while in another lobby");
            }

            try
            {
                var lobby = await SteamMatchmaking.CreateLobbyAsync();

                if (lobby.HasValue)
                {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                    Debug.Log("Created lobby");
#endif
                }
                else
                {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                    Debug.LogError($"Could not start steam lobby due to unexpected error");
#endif
                    return Utils.Result.Fail($"Could not start steam lobby due to unexpected error");
                }
            }
            catch (Exception e)
            {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                Debug.LogError($"Steam lobby setup error: {e.Message}");
#endif
                return Utils.Result.Fail($"Could not start steam lobby: {e.Message}");
            }

            return Utils.Result.Ok();
        }

        public void LeaveLobby()
        {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            Debug.Log("Leaving current lobby");
#endif
            _lobby?.Leave();
            _lobby = null;
        }

        #region Handlers and registration

        private void RegisterHandlers()
        {
            SteamFriends.OnGameLobbyJoinRequested += OnLobbyJoinRequestedHandler;

            SteamMatchmaking.OnLobbyMemberJoined += OnLobbyMemberJoin;
            SteamMatchmaking.OnLobbyMemberLeave += OnLobbyMemberLeave;

            SteamMatchmaking.OnLobbyCreated += OnLobbyCreated;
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
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                Debug.LogError("Could not join lobby: " + e.Message);
#endif
            }
        }

        private void OnLobbyCreated(Result result, Lobby lobby)
        {
            lobby.SetJoinable(true);
            lobby.SetFriendsOnly();
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            Debug.Log($"Lobby created: {lobby.Id}");
#endif
        }

        private void OnLobbyEnteredHandler(Lobby lobby)
        {
            if (_lobby.HasValue)
            {
                lobby.Leave();
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                Debug.LogWarning("You can not join two lobbies at the same time");
#endif
                return;
            }
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            Debug.Log($"Entered lobby with id {lobby.Id}");
#endif
            _lobby = lobby;
            OnLobbyEntered?.Invoke(lobby);
        }

        private void OnLobbyMemberJoin(Lobby lobby, Friend friend)
        {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            Debug.Log($"Member joined steam lobby with id {friend.Id}");
#endif
        }

        private void OnLobbyMemberLeave(Lobby lobby, Friend friend)
        {
#if DEVELOPMENT_BUILD || UNITY_EDITOR   
            Debug.Log($"Member left steam lobby with id {friend.Id}");
#endif
        }

        #endregion


        public SteamId SteamId => SteamClient.SteamId;
        public bool IsLobbyOwner => _lobby?.Owner.Id == SteamClient.SteamId;
        public ulong? LobbyId => _lobby?.Id;
    }
}