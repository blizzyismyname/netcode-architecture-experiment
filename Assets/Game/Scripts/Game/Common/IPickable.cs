using Game.Items;

namespace Game.Common
{
    public interface IPickable : IInteractable
    {
        InventoryItem Item { get; }
        int StackAmount { get; }
        void PickUp(int amount);
    }
}