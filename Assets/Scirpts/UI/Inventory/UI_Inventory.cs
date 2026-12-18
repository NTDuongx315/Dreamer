using System;
using System.Collections.Generic;
using UnityEngine;

public class UI_Inventory : MonoBehaviour
{
    private Inventory_Player inventory;
    private UI_EquipSlot[] uiEquipSlot;

    [SerializeField] private UI_ItemSlotParent itemSlotParent;
    [SerializeField] private Transform uiEquipSlotParent;
    
    private void Awake()
    {
        uiEquipSlot = uiEquipSlotParent.GetComponentsInChildren<UI_EquipSlot>();
        
        inventory = FindFirstObjectByType<Inventory_Player>();
        inventory.OnInventoryChange += UpdateUI;
        
        UpdateUI();
    }

    private void UpdateUI()
    {
        itemSlotParent.UpdateSlots(inventory.itemsList);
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
}
