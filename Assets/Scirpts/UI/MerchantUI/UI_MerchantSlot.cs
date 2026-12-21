using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_MerchantSlot : UI_ItemSlot
{
    private Inventory_Shop merchant;
    
    public enum MerchantSlotType { MerchantSlot, PlayerSlot }
    public MerchantSlotType slotType;

    public override void OnPointerDown(PointerEventData eventData)
    {
        if (itemInSlot == null) return;
        
        bool rightButton= eventData.button == PointerEventData.InputButton.Right;
        bool leftButton = eventData.button == PointerEventData.InputButton.Left;

        if (slotType == MerchantSlotType.PlayerSlot)
        {
            if (rightButton)
            {
                bool fullstack = Input.GetKey(KeyCode.LeftControl);
                merchant.TrySellItem(itemInSlot, fullstack);
            }
            else if (leftButton)
            {
                base.OnPointerDown(eventData);
            }
        }
        
        else if (slotType == MerchantSlotType.MerchantSlot)
        {
            if (leftButton) return;

            bool fullstack = Input.GetKey(KeyCode.LeftControl);
            merchant.TryBuyItem(itemInSlot, fullstack);
        }

        ui.itemToolTip.ShowTooltip(false, null);
    }

    public void SetupMerchantUI(Inventory_Shop merchant) => this.merchant = merchant;
}
