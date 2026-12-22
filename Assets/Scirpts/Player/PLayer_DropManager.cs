using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class PLayer_DropManager : Entity_DropManager
{
    [Header("PLayer Drop details")] 
    [Range(0, 100)] 
    [SerializeField] private float chanceToLooseItem = 90;
    private Inventory_Player inventory;

    private void Awake()
    {
        inventory = GetComponent<Inventory_Player>();            
    }

    public override void DropItems()
    {
        List<Inventory_Item> inventoryCopy = new List<Inventory_Item>(inventory.itemsList);
        List<Inventory_EquipmentSlot> equipCopy = new List<Inventory_EquipmentSlot>(inventory.equipList);

        foreach (var item in inventoryCopy)
        {
            if (Random.Range(0, 100) < chanceToLooseItem)
            {
                CreateItemDrop(item.itemData);
                inventory.RemoveFullStack(item);
            }
        }

        foreach (var equip in equipCopy)
        {   
            if (Random.Range(0, 100) < chanceToLooseItem && equip.HasItem())
            {
                var item = equip.GetEquipedItem();
                CreateItemDrop(item.itemData);
                inventory.RemoveFullStack(item);
            }
        }
    }
}
