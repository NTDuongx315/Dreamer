using UnityEngine;
using UnityEngine.EventSystems;

//có tổng 4 button categories tương đương weapon, armor, trinket, posion, mỗi button category sẽ được assign UI_CraftListButton script
//bằng cách này, khi asign ItemCraftListDataSO to the script, khi click vào button type nào thì sẽ hiện ra crafting item phù hợp với equipmentItem.itemtype đó.
//nói cách khác asign sẵn 1 lượng item crafting nhất định vào mỗi button category, ấn vào là pop up ra hết.
public class UI_CraftListButton : MonoBehaviour
{
    [SerializeField] private ItemListDataSO craftData;
    private UI_CraftSlot[] craftSlots;
    
    public void SetCraftSlots(UI_CraftSlot[] craftSlots) => this.craftSlots = craftSlots;

    public void UpdateCraftSlots()
    {
        if (craftData == null) return;

        foreach (var slot in craftSlots)
        {
            slot.gameObject.SetActive(false);
        }

        for (int i = 0; i < craftData.itemList.Length; i++)
        {
            ItemDataSO itemData = craftData.itemList[i];
            
            if(itemData == null) continue;
            
            craftSlots[i].gameObject.SetActive(true);
            craftSlots[i].SetupButton(itemData);
        }
    }
    
}
