using System;
using UnityEngine;

public class UI_EquipSlot : UI_ItemSlot
{
    public ItemType slotType;

    private void OnValidate()
    {
        gameObject.name = "UI_EquipSlot - " + slotType.ToString();
    }
}
