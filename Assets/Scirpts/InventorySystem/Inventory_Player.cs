using System.Collections.Generic;
using UnityEngine;

public class Inventory_Player : Inventory_Base
{
    public int gold = 10000;
    
    private Player player;
    public List<Inventory_EquipmentSlot> equipList;
    public Inventory_Storage storage { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        player = GetComponent<Player>();
        storage = FindFirstObjectByType<Inventory_Storage>();
    }

    public void TryEquipItem(Inventory_Item item)
    {
        Inventory_Item inventoryItem = FindItem(item.itemData);
        var matchingSlots = equipList.FindAll(slot => slot.slotType == item.itemData.itemType);

        if (matchingSlots.Count == 0) return;
        
        // STEP 1: Try to find empty slot and equip item
        foreach (var slot in matchingSlots)
        {
            if (slot.HasItem() == false)
            {
                EquipItem(inventoryItem, slot);
                return;
            }
        }
        
        //Step 2: No empty slot ? Replace first one
        var slotReplace = matchingSlots[0]; //take the replacement SLOTs as the first matching slots the itemtype
        var itemToUnequip = slotReplace.equipedItem; //take the itemand assigned to itemToUnequip
        
        UnequipItem(itemToUnequip, slotReplace != null);
        EquipItem(inventoryItem, slotReplace);
    }

    private void EquipItem(Inventory_Item itemToEquip, Inventory_EquipmentSlot slot)
    {
        float savedHealthPercent = player.health.GetHealthPercent();
        
        slot.equipedItem = itemToEquip;
        slot.equipedItem.AddModifiers(player.stat);
        slot.equipedItem.AddItemEffect(player);
        
        player.health.SetHealthPercent(savedHealthPercent);
        RemoveOneItem(itemToEquip);
    }

    public void UnequipItem(Inventory_Item itemToUnequip, bool replacingItem = false)
    {
        if (CanAddItem(itemToUnequip) == false && replacingItem == false)
            return;
        
        float savedHealthPercent = player.health.GetHealthPercent();

        var slotToUnequip = equipList.Find(slot => slot.equipedItem == itemToUnequip);
        if (slotToUnequip != null)
            slotToUnequip.equipedItem = null;
        
        itemToUnequip.RemoveModifiers(player.stat);
        itemToUnequip.RemoveItemEffect();
        
        player.health.SetHealthPercent(savedHealthPercent);
        AddItem(itemToUnequip);
    }
}
