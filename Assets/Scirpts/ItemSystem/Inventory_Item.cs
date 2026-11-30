using System;
using UnityEngine;

[Serializable]
public class Inventory_Item
{
    public ItemDataSO itemData;
    public int stackSize = 1;
    
    public ItemModifier[] modifiers { get; private set; }

    public Inventory_Item(ItemDataSO itemData)  //need a constructor in order to create items in the inventory
    {
        this.itemData = itemData;
        modifiers = GetEquipmentData()?.modifier;
    }

    public void AddModifiers(Entity_Stats playerStats)
    {
        foreach (var mod in modifiers)
        {
            Stat statToModify = playerStats.GetStatByType(mod.statType);
            statToModify.AddModifier(mod.value, itemData.itemName);
        }
    }

    public void RemoveModifiers(Entity_Stats playerStats)
    {
        foreach (var mod in modifiers)
        {
            Stat statToModify = playerStats.GetStatByType(mod.statType);
            statToModify.RemoveModifier(itemData.itemName);
        }
    }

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
