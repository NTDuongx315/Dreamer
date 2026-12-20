using UnityEngine;

[CreateAssetMenu(fileName = "List of Craft Items - ", menuName = "RPG Setup/ Item Data/ Item Craft List")]
public class ItemCraftListDataSO : ScriptableObject
{
    public ItemDataSO[] itemList;
}
