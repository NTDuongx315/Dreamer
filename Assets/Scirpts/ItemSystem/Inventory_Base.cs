using System.Collections.Generic;
using UnityEngine;

public class Inventory_Base : MonoBehaviour
{
    public int maxInventorySlots = 10;
    public List<Inventory_Item> itemsList = new List<Inventory_Item>();

    public bool CanAddItem() => itemsList.Count < maxInventorySlots;
    
    public void AddItem(Inventory_Item itemToAdd)
    {
        itemsList.Add(itemToAdd);
    }
}
