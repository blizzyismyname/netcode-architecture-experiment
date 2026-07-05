using UnityEngine;

namespace Game.Items
{
    [System.Serializable]
    public struct InventoryItem
    {
        [field: SerializeField] public InventoryItemId Id { get; private set; }
        [field: SerializeField] public int MaxStack { get; private set; }
        [field: SerializeField] public string Description { get; private set; }
        [field: SerializeField] public Sprite InventorySprite { get; private set; }
        [field: SerializeField] public GameObject HoldablePrefab { get; private set; }

        public InventoryItem(InventoryItemId id, int maxStack, string description, Sprite inventorySprite, GameObject holdablePrefab)
        {
            Id = id;
            MaxStack = maxStack;
            Description = description;
            InventorySprite = inventorySprite;
            HoldablePrefab = holdablePrefab;
        }
    }
}