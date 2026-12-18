using System.Collections.Generic;
using UnityEngine;

public class UI_ItemSlotParent : MonoBehaviour //ban đầu mỗi item_slot sẽ được gán UI_Itemslot và có hàm Updateslot cho từng item 1 manually
//nhưng bằng cách dùng cái itemslotparent này thì sẽ gán cho các class cha mà chứa tập con trong đó. tự động duyệt các phần tử con và update cho chúng.
{
    private UI_ItemSlot[] slot;

    public void UpdateSlots(List<Inventory_Item> itemsList)
    {
        if (slot == null)
            slot = GetComponentsInChildren<UI_ItemSlot>();
        
        for (int i = 0; i < slot.Length; i++)
        {
            //there will be some possible case that in the player-inventory only have 2 items but 10 slot on UI so 
            if (i < itemsList.Count) //check if i is still in range of player-inventory so update item slot with the sprite and infor of that item.
            {
                slot[i].UpdateSlot(itemsList[i]);
            }
            else //if the index is out of the player-inventory means there is actually no more items so update ui item slot as null
            {
                slot[i].UpdateSlot(null);
            }
        }
    }    
}
