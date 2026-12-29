using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Inventory_Storage : Inventory_Base
{
    public Inventory_Player playerInventory {get; private set;}
    public List<Inventory_Item> materialStash;

    public void CraftItem(Inventory_Item itemToCraft)
    {
        ConsumeMaterials(itemToCraft);
        playerInventory.AddItem(itemToCraft);
    }
    
    public bool CanCraftItem(Inventory_Item itemToCraft)
    {
        return haveEnoughMaterials(itemToCraft) && playerInventory.CanAddItem(itemToCraft);
    }
    
    private void ConsumeMaterials(Inventory_Item itemToCraft)
    {
        foreach (var requiredItem in itemToCraft.itemData.craftRecipe)
        {
            int amountToConsume = requiredItem.stackSize;

            amountToConsume -=ConsumeMaterialAmount(playerInventory.itemsList, requiredItem);

            if(amountToConsume > 0)
                amountToConsume -= ConsumeMaterialAmount(itemsList, requiredItem);

            if(amountToConsume > 0)
                amountToConsume -= ConsumeMaterialAmount(materialStash, requiredItem);
        }
    }

    private int ConsumeMaterialAmount(List<Inventory_Item> itemsList, Inventory_Item itemNeeded)
    {
        int amountNeeded = itemNeeded.stackSize;
        int consumeAmount = 0;

        foreach (var item in itemsList)
        {
            if (item.itemData != itemNeeded.itemData) continue;
            
            int removeAmount = Mathf.Min(item.stackSize, amountNeeded - consumeAmount);
            item.stackSize -= removeAmount;
            consumeAmount += removeAmount;
            
            if(item.stackSize <= 0)
                itemsList.Remove(item);

            if (consumeAmount >= amountNeeded)
                break;
        }
        return consumeAmount; 
    }

    private bool haveEnoughMaterials(Inventory_Item itemToCraft)
    {
        foreach (var requireMaterial in itemToCraft.itemData.craftRecipe)
        {
            if(GetAvailableAmount(requireMaterial.itemData) < requireMaterial.stackSize)
                return false;
        }

        return true;
    }

    public int GetAvailableAmount(ItemDataSO requiredItem)
    {
        int amount = 0;
        
        foreach (var item in playerInventory.itemsList)
        {
            if(item.itemData == requiredItem)
                amount += item.stackSize;
        }
        
        foreach (var item in itemsList)
        {
            if(item.itemData == requiredItem)
                amount += item.stackSize;
        }
        
        foreach (var item in materialStash)
        {
            if(item.itemData == requiredItem)
                amount += item.stackSize;
        }
        
        return amount;
    }
    
    private Inventory_Item StackableInStash(Inventory_Item itemToAdd)
    {
        return materialStash.Find(item => item.itemData == itemToAdd.itemData && item.CanAddStack());

    }

    public void AddMaterialToStash(Inventory_Item itemToAdd)
    {
        var stackableItem = StackableInStash(itemToAdd);
        if (stackableItem != null)
            stackableItem.AddStack();
        else
        {
            var newItemToAdd= new Inventory_Item(itemToAdd.itemData);
            materialStash.Add(newItemToAdd);
        }
        
        TriggerUpdateUI();
        materialStash = materialStash.OrderBy(item => item.itemData.name).ToList();
    }
     
    public void SetInventory(Inventory_Player inventory) => playerInventory = inventory; //with this function, it can help to know which inventory is storage or player_inventory

    public void FromPlayerToStorage(Inventory_Item item, bool fullStack)
    {
        int transferAmount = fullStack ? item.stackSize : 1;

        for (int i = 0; i < transferAmount; i++)
        {
            if (CanAddItem(item))
            {
                //nếu không có dòng khởi tạo vật phẩm mới này, việc transfer item giữa inventory_player và stprage là cùng 1 item reference xuyên suốt
                //vậy nên việc khởi tạo 1 var mới là cần thiết để nó riêng biệt hẳn giữa 2 bên.
                var itemToTransfer = new Inventory_Item(item.itemData); 
                playerInventory.RemoveOneItem(item);
                AddItem(itemToTransfer);
            }
        }

        TriggerUpdateUI();
    }
    
    public void FromStorageToPlayer(Inventory_Item item, bool fullStack)
    {
        int transferAmount = fullStack ? item.stackSize : 1;

        for (int i = 0; i < transferAmount; i++)
        {
            if (CanAddItem(item))
            {
                var itemToTransfer = new Inventory_Item(item.itemData);
                RemoveOneItem(item);
                playerInventory.AddItem(itemToTransfer);
            }
        }
        TriggerUpdateUI();
    }
    
    public override void SaveData(ref GameData data)
    {
        base.SaveData(ref data);
        data.storageItems.Clear();
        
        foreach (var item in itemsList)
        {
            if (item != null && item.itemData != null)
            {
                string saveID = item.itemData.saveID;

                if (data.storageItems.ContainsKey(saveID) == false)
                    data.storageItems[saveID] = 0;
                
                data.storageItems[saveID] += item.stackSize;
            }
        }
        
        data.storageMaterials.Clear();
        foreach (var item in materialStash)
        {
            if (item != null && item.itemData != null)
            {
                string saveID = item.itemData.saveID;

                if (data.storageMaterials.ContainsKey(saveID) == false)
                    data.storageMaterials[saveID] = 0;
                
                data.storageMaterials[saveID] += item.stackSize;
            }
        }
    }

    public override void LoadData(GameData data)
    {
        itemsList.Clear();
        materialStash.Clear();
        
        foreach (var entry in data.storageItems)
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
        
        foreach (var entry in data.storageMaterials)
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
                AddMaterialToStash(itemToLoad);
            }
        }
        
        TriggerUpdateUI();
    }
}
