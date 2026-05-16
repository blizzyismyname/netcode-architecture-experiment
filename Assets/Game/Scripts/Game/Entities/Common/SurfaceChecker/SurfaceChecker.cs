using UnityEngine;

namespace Game.Entities
{
    public class SurfaceChecker
    {
        private readonly SurfaceCheckerConfig _config;
        private readonly Transform _entityTransform;

        public bool IntersectedLastTick { get; private set; }
        public bool Intersecting { get; private set; }
        public RaycastHit IntersectionInfo { get; private set; }
        public bool ChangedSinceLastTick { get; private set; }

        public SurfaceChecker(SurfaceCheckerConfig config, Transform entityTransform)
        {
            _config = config;
            _entityTransform = entityTransform;
        }

        public void Tick()
        {
            bool isIntersecting = Physics.SphereCast(
                _entityTransform.position + _config.Origin, 
                _config.Radius, 
                _config.Direction, 
                out RaycastHit info, 
                _config.MaxDistance, 
                _config.Mask);

            IntersectionInfo = info;

            IntersectedLastTick = Intersecting;
            Intersecting = isIntersecting;
            ChangedSinceLastTick = IntersectedLastTick != Intersecting;
        }
    }
}