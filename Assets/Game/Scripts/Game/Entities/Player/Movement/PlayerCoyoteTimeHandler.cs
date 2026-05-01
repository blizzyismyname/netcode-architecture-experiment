using Infrastructure.Networking;

namespace Game.Entities
{
    public class PlayerCoyoteTimeHandler
    {
        private readonly SurfaceChecker _groundChecker;
        private readonly PlayerConfig _playerConfig;

        public bool CoyoteTime { get; private set; }

        private float _timer;

        public PlayerCoyoteTimeHandler(SurfaceChecker groundChecker, PlayerConfig playerConfig)
        {
            _groundChecker = groundChecker;
            _playerConfig = playerConfig;
        }

        public void Tick()
        {
            _timer -= Constants.SIMULATION_DELTA_TIME;

            if (_timer < 0) CoyoteTime = false;

            if (!_groundChecker.Intersecting && _groundChecker.ChangedSinceLastTick) return;

            _timer = _playerConfig.CoyoteTime;

            CoyoteTime = true;
        }

        public bool GetAndReset()
        {
            if (CoyoteTime)
            {
                CoyoteTime = false;
                return true;
            }

            return false;
        }
    }
}