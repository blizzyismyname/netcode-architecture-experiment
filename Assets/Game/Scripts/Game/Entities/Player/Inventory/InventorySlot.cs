using Game.Items;
using System;

namespace Game.Entities
{
    public class InventorySlot
    {
        public event Action<InventoryItem, int> OnSlotUpdate;

        public InventoryItem ContainingItem { get; private set; }
        public int ItemsAmount { get; private set; }

        public void AddItems(InventoryItem item, int amount)
        {
            if (!CanAddItems(item, amount))
                return;

            ContainingItem = item;
            ItemsAmount += amount;

            OnSlotUpdate?.Invoke(ContainingItem, ItemsAmount);
        }

        public InventoryItem RemoveItems(int amount)
        {
            if (amount >= ItemsAmount)
                return InventoryItemUtils.NullItem;

            var lastContainingItem = ContainingItem;

            ItemsAmount -= amount;

            if (ItemsAmount == 0)
                ContainingItem = InventoryItemUtils.NullItem;

            OnSlotUpdate?.Invoke(ContainingItem, ItemsAmount);
            return lastContainingItem;
        }

        public bool CanAddItems(InventoryItem item, int amount) => ContainingItem.Id == InventoryItemId.null_item || (ContainingItem.Id == item.Id && ItemsCountUntilFull > 0);
        public int ItemsCountUntilFull => ContainingItem.MaxStack - ItemsAmount;
    }
}