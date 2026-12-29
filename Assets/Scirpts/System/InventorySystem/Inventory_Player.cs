using System.Collections.Generic;
using UnityEngine;
using System;

public class Inventory_Player : Inventory_Base
{
    public event Action<int> OnQuickSlotUsed;
    
    public List<Inventory_EquipmentSlot> equipList;
    public Inventory_Storage storage { get; private set; }

    [Header("Quick Item Slot")] 
    public Inventory_Item[] quickItems = new Inventory_Item[2];

    [Header("Gold Info")]
    public int gold = 10000;
    protected override void Awake()
    {
        base.Awake();
        storage = FindFirstObjectByType<Inventory_Storage>();
    }

    public void SetQuickItemInSlot(int slotNumber, Inventory_Item itemToSet)
    {
        quickItems[slotNumber - 1] = itemToSet;
        TriggerUpdateUI();
    }

    public void TryUseItemInSlot(int passedSlotnumber)
    {//ví dụ đang có 2 stack small potion bên trong inventory 
        int slotnumber = passedSlotnumber - 1; //asigned stack1 vào quickslot đầu tiên 
        var itemToUse = quickItems[slotnumber];
        if (itemToUse == null) return;
        
        TryUseItem(itemToUse); //sử dụng stack item đó sẽ có 2 trường hợp, 1 đó là dùng xong nhưng stack item đó vẫn còn thì tiếp  tục --

        if (FindItem(itemToUse) == null) //trường hợp 2 là khi dùng vừa hết stack1 hay finditem(itemtouse) == null
        {// note ở đây là, hàm finditem sẽ return về item theo dạng là object ví dụ stack1 và stack2 dù cùng là samll potion nhưng vẫn là 2 object riêng
            quickItems[slotnumber] = FindSameItem(itemToUse);// stack1 hết thì kiểm tra xem còn stack nào mà cũng là small potion không thì asigned lại vào quickslot dùng tiếp.
        }
        
        TriggerUpdateUI();
        OnQuickSlotUsed?.Invoke(slotnumber);
    }

    public void TryEquipItem(Inventory_Item item)
    {
        Inventory_Item inventoryItem = FindItem(item);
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
        slot.equipedItem.AddModifiers(player.stats);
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
        
        itemToUnequip.RemoveModifiers(player.stats);
        itemToUnequip.RemoveItemEffect();
        
        player.health.SetHealthPercent(savedHealthPercent);
        AddItem(itemToUnequip);
    }

    public override void SaveData(ref GameData data)
    {
        data.gold = gold;
        data.inventory.Clear();
        data.equipedItems.Clear();

        foreach (var item in itemsList)
        {
            if (item != null && item.itemData != null)
            {
                string saveID = item.itemData.saveID;

                if (data.inventory.ContainsKey(saveID) == false)
                    data.inventory[saveID] = 0;
                
                data.inventory[saveID] += item.stackSize;
            }
        }

        foreach (var slot in equipList)
        {
            if (slot.HasItem())
                data.equipedItems[slot.equipedItem.itemData.saveID] = slot.slotType;
        }
    }
    
    public override void LoadData(GameData data)
    {
        gold = data.gold;

        foreach (var entry in data.inventory)
        {
            string saveId = entry.Key;
            int stackSize = entry.Value;
            
            ItemDataSO itemData = itemDatabase.GetItemData(saveId);

            if (itemData == null)
            {
                Debug.LogWarning("Item not found: " + saveId);
                continue;
            }

            for (int i = 0; i < stackSize; i++)
            {
                Inventory_Item itemToLoad = new Inventory_Item(itemData);
                AddItem(itemToLoad);
            }
        }

        foreach (var entry in data.equipedItems)
        {
            string saveID = entry.Key;
            ItemType loadedSlotType = entry.Value;
            
            ItemDataSO itemData = itemDatabase.GetItemData(saveID);
            Inventory_Item itemToLoad = new Inventory_Item(itemData);
            var slot = equipList.Find(slot => slot.slotType == loadedSlotType && slot.HasItem() == false);
            
            slot.equipedItem = itemToLoad;
            slot.equipedItem.AddModifiers(player.stats);
            slot.equipedItem.AddItemEffect(player);
        }
        
        TriggerUpdateUI();
    }
}
