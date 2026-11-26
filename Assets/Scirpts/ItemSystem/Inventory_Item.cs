using System;
using UnityEngine;

[Serializable]
public class Inventory_Item
{
    public ItemDataSO itemData;

    public Inventory_Item(ItemDataSO itemData)  //need a constructor in order to create items in the inventory
    {
        this.itemData = itemData;
    }
}
