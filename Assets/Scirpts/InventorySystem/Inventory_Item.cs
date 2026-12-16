using System;
using UnityEngine;

[Serializable]
public class Inventory_Item
{
    private string itemID;
    
    public ItemDataSO itemData;
    public int stackSize = 1;
    
    public ItemModifier[] modifiers { get; private set; }
    public ItemEffect_DataSO itemEffect;

    public Inventory_Item(ItemDataSO itemData)  //need a constructor in order to create items in the inventory
    {
        this.itemData = itemData;
        modifiers = GetEquipmentData()?.modifier;
        itemEffect = itemData.itemEffect;

        itemID = itemData.itemName + " - " + Guid.NewGuid();
    }

    public void AddModifiers(Entity_Stats playerStats)
    {
        foreach (var mod in modifiers)
        {
            Stat statToModify = playerStats.GetStatByType(mod.statType);
            statToModify.AddModifier(mod.value, itemID);
        }
    }

    public void RemoveModifiers(Entity_Stats playerStats)
    {
        foreach (var mod in modifiers)
        {
            Stat statToModify = playerStats.GetStatByType(mod.statType);
            statToModify.RemoveModifier(itemID);
        }
    }

    public void AddItemEffect(Player player) => itemEffect?.Subscribe(player);
    public void RemoveItemEffect() => itemEffect?.Unsubscribe();

    private EquipmentDataSO GetEquipmentData()
    {
        if(itemData is EquipmentDataSO equipment)
            return equipment;
        return null;
    }

    public bool CanAddStack() => stackSize < itemData.maxStackSize;
    public void AddStack() => stackSize++;
    public void RemoveStack() => stackSize--;
}
