using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory_Base : MonoBehaviour, ISaveable
{
    public event Action OnInventoryChange;
    protected Player player;
    
    [Header("ITEM DATABASE")]
    [SerializeField] protected ItemListDataSO itemDatabase;
    
    public int maxInventorySlots = 10;
    public List<Inventory_Item> itemsList = new List<Inventory_Item>();

    protected virtual void Awake()
    {
        player = GetComponent<Player>();
    }

    public void TryUseItem(Inventory_Item itemToUse)
    {
        Inventory_Item consumable = itemsList.Find(item => item == itemToUse);

        if (consumable == null) return;
        
        if (consumable.itemEffect.CanBeUse(player) == false) return;
        
        consumable.itemEffect.ExecuteEffect();

        if (consumable.stackSize > 1)
            consumable.RemoveStack();
        else 
            RemoveOneItem(consumable);
        
        OnInventoryChange?.Invoke();
    }

    public bool CanAddItem(Inventory_Item itemToAdd)
    {
        return itemsList.Count < maxInventorySlots || FindStackable(itemToAdd) != null;
    }

    public Inventory_Item FindStackable(Inventory_Item itemToAdd)
    {
        return itemsList.Find(item => item.itemData == itemToAdd.itemData && item.CanAddStack());
    }
    
    public void AddItem(Inventory_Item itemToAdd)
    {
        Inventory_Item itemInInventory = FindStackable(itemToAdd);
        
        if(itemInInventory != null)
            itemInInventory.AddStack();
        else
            itemsList.Add(itemToAdd);
        
        // call the OnInventoryChange event whenever AddItem is called, and it will activate any function that assign on it right away.
        OnInventoryChange?.Invoke(); 
    }
    //by doing this, when removed, the whole stack no matter how many of it will be remove at the same time
    // public void RemoveItem(Inventory_Item itemToRemove)
    // {
    //     itemsList.Remove(FindItem(itemToRemove.itemData));
    //     OnInventoryChange?.Invoke();
    // }
    
    //so we do this to remove one by one
    public void RemoveOneItem(Inventory_Item itemToRemove)
    {
        Inventory_Item itemInInventory = itemsList.Find(item => item == itemToRemove);
        if (itemInInventory == null)
            return;

        if (itemInInventory.stackSize > 1)
            itemInInventory.RemoveStack();
        else
            itemsList.Remove(itemToRemove);
        OnInventoryChange?.Invoke();
    }

    public void RemoveFullStack(Inventory_Item itemToRemove)
    {
        int stackCount = itemToRemove.stackSize;
        for (int i = 0; i < stackCount; i++)
            RemoveOneItem(itemToRemove);
    }

    public Inventory_Item FindItem(Inventory_Item itemToFind)
    {
        return itemsList.Find(item => item == itemToFind);
    }

    public Inventory_Item FindSameItem(Inventory_Item itemToFind)
    {
        return itemsList.Find(item => item.itemData == itemToFind.itemData);
    }
    
    public void TriggerUpdateUI() => OnInventoryChange?.Invoke();
    
    public virtual void LoadData(GameData data)
    {
    }

    public virtual void SaveData(ref GameData data)
    {
    }
}
