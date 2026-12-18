using UnityEngine;
using UnityEngine.EventSystems;

public class UI_StorageSlot : UI_ItemSlot
{
    private Inventory_Storage storage;
    
    public enum StorageType {StorageSlot, PlayerStorageSlot}
    public StorageType storageType;
    
    public void SetStorage(Inventory_Storage storage) => this.storage = storage;

    public override void OnPointerDown(PointerEventData eventData)
    {
        if (itemInSlot == null) return;

        bool transferFull = Input.GetKey(KeyCode.LeftControl);
        
        if(storageType == StorageType.StorageSlot)
            storage.FromStorageToPlayer(itemInSlot, transferFull);
        
        if (storageType == StorageType.PlayerStorageSlot)
            storage.FromPlayerToStorage(itemInSlot, transferFull);
        
        ui.skillToolTip.ShowTooltip(false,null);
    }
}
