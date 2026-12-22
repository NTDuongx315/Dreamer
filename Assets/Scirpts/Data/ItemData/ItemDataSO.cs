using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Material data - ", menuName = "RPG Setup/ Item Data/ Material Item")]

public class ItemDataSO : ScriptableObject
{
    [Header("Merchant detials")] 
    [Range(0,10000)]
    public int itemPrice = 100;
    public int minStackSizeAtShop = 1;
    public int maxStackSizeAtShop = 1;

    [Header("Drop details")] 
    [Range(0, 1000)]
    public int itemRarity = 100;
    [Range(0, 100)] 
    public float dropChane;
    [Range(0, 100)]
    public float maxDropChance = 50;
    
    [Header("Item details")]
    public string itemName;
    public Sprite itemIcon;
    public ItemType itemType;
    public int maxStackSize = 1;
    
    [Header("Item effect")] 
    public ItemEffect_DataSO itemEffect;

    [Header("Craft Details")] 
    public Inventory_Item[] craftRecipe;

    private void OnValidate()
    {
        dropChane = GetDropChance();
    }

    public float GetDropChance()
    {
        float maxRarity = 1000;
        float chance = (maxRarity - itemRarity + 5) / maxRarity * 100;
        return Mathf.Min(chance, maxDropChance);
    }
}
