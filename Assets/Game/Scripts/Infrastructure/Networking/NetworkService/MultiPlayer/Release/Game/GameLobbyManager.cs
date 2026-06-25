namespace Infrastructure.Networking
{
    internal class GameLobbyManager
    {
        private int _lobbyMemberCount;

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

        public bool CanJoin => _lobbyMemberCount < 4;
    }
}