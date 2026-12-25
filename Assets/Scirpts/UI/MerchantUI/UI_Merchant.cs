using TMPro;
using UnityEngine;

public class UI_Merchant : MonoBehaviour
{
    private Inventory_Player inventory;
    private Inventory_Shop merchant;

    [SerializeField] private TextMeshProUGUI gold;
    [Space]
    [SerializeField] private UI_ItemSlotParent merchantSlots;
    [SerializeField] private UI_ItemSlotParent inventorySlots;
    [SerializeField] private UI_EquipSlotParent uiEquipSlotParent;
    
    
    public void SetupMerchantUI(Inventory_Shop merchant, Inventory_Player inventory)
    {
        this.inventory = inventory;
        this.merchant = merchant;

        this.inventory.OnInventoryChange += UpdateSlotUI;
        this.merchant.OnInventoryChange += UpdateSlotUI;
        UpdateSlotUI();
        
        UI_MerchantSlot[] merchantSlots = GetComponentsInChildren<UI_MerchantSlot>();
        foreach (var slot in merchantSlots)
        {
            slot.SetupMerchantUI(merchant);
        }
    }

    private void UpdateSlotUI()
    {
        if (inventory == null)
            return;
        
        inventorySlots.UpdateSlots(inventory.itemsList);
        merchantSlots.UpdateSlots(merchant.itemsList);
        uiEquipSlotParent.UpdateEquipmentSlots(inventory.equipList);
        gold.text = inventory.gold.ToString("N0") + "g.";
    }
}
