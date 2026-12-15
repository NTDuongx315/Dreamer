using UnityEngine;

[CreateAssetMenu(fileName = "Material data - ", menuName = "RPG Setup/ Item Data/ Material Item")]

public class ItemDataSO : ScriptableObject
{
    public string itemName;
    public Sprite spriteIcon;
    public ItemType itemType;
    public int maxStackSize = 1;
    
    [Header("Item effect")] 
    public ItemEffect_DataSO itemEffect;
}
