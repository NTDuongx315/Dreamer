using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory_Base : MonoBehaviour
{
    public event Action OnInventoryChange;
    
    public int maxInventorySlots = 10;
    public List<Inventory_Item> itemsList = new List<Inventory_Item>();

    protected virtual void Awake()
    {
        
    }

    public bool CanAddItem() => itemsList.Count < maxInventorySlots;

    public bool CanAddToStack(Inventory_Item itemToAdd)
    {
        List<Inventory_Item> stackableItems = itemsList.FindAll(item => item.itemData == itemToAdd.itemData);

        foreach (var stack in stackableItems)
        {
            if (stack.CanAddStack())
                return true;
        }
        return false;
    }
    
    public void AddItem(Inventory_Item itemToAdd)
    {
        Inventory_Item itemInInventory = FindItem(itemToAdd.itemData);
        
        if(itemInInventory != null && itemInInventory.CanAddStack())
            itemInInventory.AddStack();
        else
            itemsList.Add(itemToAdd);
        
        // call the OnInventoryChange event whenever AddItem is called, and it will activate any function that assign on it right away.
        OnInventoryChange?.Invoke(); 
    }

    public void RemoveItem(Inventory_Item itemToRemove)
    {
        itemsList.Remove(FindItem(itemToRemove.itemData));
        OnInventoryChange?.Invoke();
    }

    public Inventory_Item FindItem(ItemDataSO itemData)
    {
        return itemsList.Find(item => item.itemData == itemData);
    }
}
