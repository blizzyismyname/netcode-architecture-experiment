namespace Infrastructure.Networking
{
    public class GameLobbyManager
    {
        private int _lobbyMemberCount;
        public LobbyPrivacy LobbyPrivacy { get; private set; }

        public void Initialize()
        {
            _lobbyMemberCount = 1;
        }

        public void OnMemberConnected()
        {
            _lobbyMemberCount++;
        }

        public void OnMemberDisconnected()
        {
            _lobbyMemberCount--;
        }

        public void SetLobbyPrivacy(LobbyPrivacy lobbyPrivacy)
        {
            LobbyPrivacy = lobbyPrivacy;
        }

        public bool CanJoin => _lobbyMemberCount < 4;
    }
}