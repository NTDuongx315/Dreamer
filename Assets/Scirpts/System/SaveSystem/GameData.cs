using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameData //cotains all data that needs to be saved
{
    public int gold;
    public List<Inventory_Item> itemList;
    public Dictionary<int, Inventory_Item> itemDict;

    public GameData()
    {
        
    }
}
