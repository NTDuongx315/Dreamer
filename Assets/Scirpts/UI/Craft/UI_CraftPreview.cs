using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_CraftPreview : MonoBehaviour
{
    private Inventory_Item itemToCraft;
    private Inventory_Storage storage; 
    private UI_CraftPreviewMaterialSlot[] craftPreviewSlots;
    
    [Header("Item Preview Setup")]
    [SerializeField] private Image itemImage;
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI itemInfo;

    public void SetupCraftPreview(Inventory_Storage storage)
    {
        this.storage = storage;
        craftPreviewSlots = GetComponentsInChildren<UI_CraftPreviewMaterialSlot>();
        foreach(var item in craftPreviewSlots)
            item.gameObject.SetActive(false);
    }

    public void ConfirmCraft()
    {
        if (itemToCraft == null) return;
        if (storage.haveEnoughMaterials(itemToCraft) && storage.playerInventory.CanAddItem(itemToCraft))
        {
            storage.ConsumeMaterials(itemToCraft);
            storage.playerInventory.AddItem(itemToCraft);
        }
        UpdateCraftPreviewSlots();
    }
    
    public void UpdateCraftPreview(ItemDataSO itemData)
    {
        itemToCraft = new Inventory_Item(itemData);
        itemImage.sprite = itemData.itemIcon;
        itemName.text = itemData.itemName;
        itemInfo.text = itemToCraft.GetItemInfo();

        UpdateCraftPreviewSlots();
    }

    private void UpdateCraftPreviewSlots()
    {
        foreach (var item in craftPreviewSlots)
            item.gameObject.SetActive(false);

        for (int i = 0; i < itemToCraft.itemData.craftRecipe.Length; i++)
        {
            Inventory_Item requiredItem = itemToCraft.itemData.craftRecipe[i];
            int availableAmount = storage.GetAvailableAmount(requiredItem.itemData);

            craftPreviewSlots[i].gameObject.SetActive(true);
            craftPreviewSlots[i].SetupMaterialSlot(requiredItem.itemData, availableAmount, requiredItem.stackSize);
        }
    }
}
