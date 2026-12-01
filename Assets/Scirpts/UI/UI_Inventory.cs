using System;
using System.Collections.Generic;
using UnityEngine;

public class UI_Inventory : MonoBehaviour
{
    private UI_ItemSlot[] uiItemSlots;
    private Inventory_Player inventory;
    private UI_EquipSlot[] uiEquipSlot;

    [SerializeField] private Transform uiEquipSlotParent;
    [SerializeField] private Transform uiItemSlotParent;
    
    private void Awake()
    {
        uiItemSlots = uiItemSlotParent.GetComponentsInChildren<UI_ItemSlot>();
        uiEquipSlot = uiEquipSlotParent.GetComponentsInChildren<UI_EquipSlot>();
        
        inventory = FindFirstObjectByType<Inventory_Player>();
        inventory.OnInventoryChange += UpdateUI;
        
        UpdateUI();
    }

    private void UpdateUI()
    {
        UpdateInventorySlots();
        UpdateEquipmentSlots();
    }

    private void UpdateEquipmentSlots()
    {
        List<Inventory_EquipmentSlot> playerEquipList = inventory.equipList;

        for (int i = 0; i < uiEquipSlot.Length; i++)
        {
            var playerEquipSlot = playerEquipList[i];

            if (playerEquipSlot.HasItem() == false)
                uiEquipSlot[i].UpdateSlot(null);
            else
                uiEquipSlot[i].UpdateSlot(playerEquipSlot.equipedItem);
        }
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
