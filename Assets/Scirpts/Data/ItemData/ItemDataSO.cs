using UnityEngine;

[CreateAssetMenu(fileName = "Material data - ", menuName = "RPG Setup/ Item Data/ Material Item")]

public class ItemDataSO : ScriptableObject
{
    public string itemName;
    public Sprite itemIcon;
    public ItemType itemType;
    public int maxStackSize = 1;
    
    [Header("Item effect")] 
    public ItemEffect_DataSO itemEffect;

    [Header("Craft Details")] public Inventory_Item[] craftRecipe;
}
