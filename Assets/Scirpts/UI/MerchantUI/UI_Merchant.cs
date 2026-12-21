using UnityEngine;

public class UI_Merchant : MonoBehaviour
{
    private Inventory_Player inventory;
    private Inventory_Shop merchant;

    [SerializeField] private UI_ItemSlotParent merchantSlots;
    [SerializeField] private UI_ItemSlotParent inventorySlots;
    
    public void SetupMerchantUI(Inventory_Shop merchant, Inventory_Player inventory)
    {
        this.inventory = inventory;
        this.merchant = merchant;

        merchant.OnInventoryChange += UpdateSlotUI;
        UpdateSlotUI();
        
        UI_MerchantSlot[] merchantSlots = GetComponentsInChildren<UI_MerchantSlot>();
        foreach (var slot in merchantSlots)
        {
            slot.SetupMerchantUI(merchant);
        }
    }

    private void UpdateSlotUI()
    {
        inventorySlots.UpdateSlots(inventory.itemsList);
        merchantSlots.UpdateSlots(merchant.itemsList);
    }
}
