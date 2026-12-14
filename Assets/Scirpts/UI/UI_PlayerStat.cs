using System;
using UnityEngine;

public class UI_PlayerStat : MonoBehaviour
{
    private UI_StatSlot[] uiStatSlots;
    private Inventory_Player inventory;

    private void Awake()
    {
        uiStatSlots = GetComponentsInChildren<UI_StatSlot>();
        
        inventory= FindFirstObjectByType<Inventory_Player>();
        inventory.OnInventoryChange += UpdateStatUI;
    }

    private void Start()
    {
        UpdateStatUI();
    }

    private void UpdateStatUI()
    {
        foreach (UI_StatSlot slot in uiStatSlots)
            slot.UpdateStatValue();
    }
}
