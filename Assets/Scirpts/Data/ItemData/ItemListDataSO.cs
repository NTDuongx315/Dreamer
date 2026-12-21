using UnityEngine;

[CreateAssetMenu(fileName = "List of Items - ", menuName = "RPG Setup/ Item Data/ Item List")]
public class ItemListDataSO : ScriptableObject
{
    public ItemDataSO[] itemList;
}
