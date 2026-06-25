using Game.Items;
using UnityEngine;

namespace Game.Entities
{
    public class PlayerInventory : MonoBehaviour
    {
        public delegate void SlotUpdateCallback(int slotId, InventoryItem containingItem, int amount);

        public event SlotUpdateCallback OnSlotUpdate;

        private InventorySlot[] _slots;

        public void Initialize(InventorySlot[] slots)
        {
            _slots = slots;
        }

        public bool TryAddItems(InventoryItem item, int amount)
        {
            var slotId = FindSuitableSlot(item, amount);

            if (slotId != -1)
            {
                _slots[slotId].AddItems(item, amount);

                OnSlotUpdate?.Invoke(slotId, _slots[slotId].ContainingItem, _slots[slotId].ItemsAmount);

                return true;
            }

            return false;
        }

        public bool TryRemoveItems(int amount, int slotId)
        {
            if (slotId > _slots.Length - 1)
                return false;

            if (_slots[slotId].ItemsCountUntilFull < amount)
                return false;

            _slots[slotId].RemoveItems(amount);

            OnSlotUpdate?.Invoke(slotId, _slots[slotId].ContainingItem, _slots[slotId].ItemsAmount);

            return true;
        }

        public InventoryItem GetItem(int slotId)
        {
            return _slots[slotId].ContainingItem;
        }

        public int AmountCanBeAdded(InventoryItem item)
        {
            int maxAmount = 0;

            for (int i = 0; i < _slots.Length; i++)
            {
                if (_slots[i].ContainingItem.Id == item.Id)
                    maxAmount = Mathf.Max(_slots[i].ItemsCountUntilFull, maxAmount);
            }

            return maxAmount;
        }

        private int FindSuitableSlot(InventoryItem item, int amount)
        {
            for (int i = 0; i < _slots.Length; i++)
            {
                if (_slots[i].CanAddItems(item, amount))
                    return i;
            }

            return -1;
        }
    }
}