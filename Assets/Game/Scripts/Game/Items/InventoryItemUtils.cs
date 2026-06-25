namespace Game.Items
{
    public class InventoryItemUtils
    {
        public static InventoryItem NullItem =>
            new InventoryItem(
                InventoryItemId.null_item,
                0,
                string.Empty,
                null,
                null
                );
    }
}