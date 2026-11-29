using System;
using System.Collections.Generic;
using UnityEngine;

public class UI_Inventory : MonoBehaviour
{
    private UI_ItemSlot[] uiItemSlots;
    private Inventory_Base inventory;

    private void Awake()
    {
        uiItemSlots = GetComponentsInChildren<UI_ItemSlot>();
        
        inventory = FindFirstObjectByType<Inventory_Base>();
        inventory.OnInventoryChange += UpdateInventorySlots;
    }
    
    private void UpdateInventorySlots()
    {
        List<Inventory_Item> itemsList = inventory.itemsList;

        for (int i = 0; i < uiItemSlots.Length; i++)
        {
            //there will be some possible case that in the player-inventory only have 2 items but 10 slot on UI so 
            if (i < itemsList.Count) //check if i is still in range of player-inventory so update item slot with the sprite and infor of that item.
            {
                uiItemSlots[i].UpdateSlot(itemsList[i]);
            }
            else //if the index is out of the player-inventory means there is actually no more items so update ui item slot as null
            {
                uiItemSlots[i].UpdateSlot(null);
            }
        }
    }
}
