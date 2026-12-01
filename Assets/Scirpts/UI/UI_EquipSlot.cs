using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_EquipSlot : UI_ItemSlot, IPointerDownHandler
{
    public ItemType slotType;

    private void OnValidate()
    {
        gameObject.name = "UI_EquipSlot - " + slotType.ToString();
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        if (itemInSlot == null)
            return;
        inventory.UnequipItem(itemInSlot);
    }
}
