using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class UI_ItemSlot : MonoBehaviour, IPointerDownHandler
{
    public Inventory_Item itemInSlot { get; private set; }
    protected Inventory_Player inventory;
        
    [Header("Ui Slot Item")] 
    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI itemStackSize;

    private void Awake()
    {
        inventory = FindAnyObjectByType<Inventory_Player>();
    }

    public virtual void OnPointerDown(PointerEventData eventData)
    {
        if (itemInSlot == null)
            return;
        inventory.TryEquipItem(itemInSlot);
    }
    
    public void UpdateSlot(Inventory_Item item)
    {
        itemInSlot = item;
        if (itemInSlot == null) //UI item slot is null
        {
            itemStackSize.text = "";
            itemIcon.color = Color.clear;
            return;
        }

        Color color = Color.white; color.a = .9f;
        itemIcon.color = color;
        itemIcon.sprite = itemInSlot.itemData.spriteIcon;
        itemStackSize.text = item.stackSize.ToString();
    }
}
