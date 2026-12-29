using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameData //cotains all data that needs to be saved
{
    public int gold;
    public List<Inventory_Item> itemList;
    public SerializableDict<string, int> inventory;
    public SerializableDict<string, int> storageItems;
    public SerializableDict<string, int> storageMaterials;
    
    public SerializableDict<string, ItemType> equipedItems;

    public GameData()
    {
        inventory = new SerializableDict<string, int>();
        storageItems = new SerializableDict<string, int>();
        storageMaterials = new SerializableDict<string, int>();
        
        equipedItems = new SerializableDict<string, ItemType>();
    }
}
