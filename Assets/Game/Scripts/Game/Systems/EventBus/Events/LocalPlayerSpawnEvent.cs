using Game.Entities;

namespace Game.Events
{
    public readonly struct LocalPlayerSpawnEvent
    {
        public readonly PlayerLinker PlayerLinker;
        
        public LocalPlayerSpawnEvent(PlayerLinker playerLinker)
        {
            PlayerLinker = playerLinker;
        }
    }
}