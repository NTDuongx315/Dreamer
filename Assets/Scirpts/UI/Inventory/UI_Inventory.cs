using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_Inventory : MonoBehaviour
{
    private Inventory_Player inventory;

    [SerializeField] private UI_ItemSlotParent itemSlotParent;
    [SerializeField] private UI_EquipSlotParent uiEquipSlotParent;
    [SerializeField] private TextMeshProUGUI gold;
    
    private void Awake()
    {
        inventory = FindFirstObjectByType<Inventory_Player>();
        inventory.OnInventoryChange += UpdateUI;
        
        UpdateUI();
    }

    private void OnEnable()
    {
        if (inventory == null) return;
        
        UpdateUI();
    }

    private void UpdateUI()
    {
        itemSlotParent.UpdateSlots(inventory.itemsList);
        uiEquipSlotParent.UpdateEquipmentSlots(inventory.equipList);
        gold.text = inventory.gold.ToString("N0") + "g.";
    }
}
