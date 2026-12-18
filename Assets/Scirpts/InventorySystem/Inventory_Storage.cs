using UnityEngine;

public class Inventory_Storage : Inventory_Base
{
    private Inventory_Player playerInventory;
    
    public void SetInventory(Inventory_Player inventory) => playerInventory = inventory; //with this function, it can help to know which inventory is storage or player_inventory

    public void FromPlayerToStorage(Inventory_Item item)
    {
        if (CanAddItem(item))
        {
            playerInventory.RemoveItem(item);
            AddItem(item);
        }
        
        TriggerUpdateUI();
    }
    
    public void FromStorageToPlayer(Inventory_Item item)
    {
        if (CanAddItem(item))
        {
            RemoveItem(item);
            playerInventory.AddItem(item);
        }
        
        TriggerUpdateUI();
    }
}
