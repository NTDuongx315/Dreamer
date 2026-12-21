using UnityEngine;

public class Object_NPCMerchant : Object_NPC, IInteractable
{
    private Inventory_Player inventory;
    private Inventory_Shop merchant;
    
    protected override void Awake()
    {
        base.Awake();
        merchant = GetComponent<Inventory_Shop>();
    }
    
    protected override void Update()
    {
        base.Update();

        if (Input.GetKeyDown(KeyCode.Z))
            merchant.FillShopList();
    }
    
    public void Interact()
    {
        ui.merchantUI.SetupMerchantUI(merchant, inventory);
        ui.merchantUI.gameObject.SetActive(true);
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        inventory = player.GetComponent<Inventory_Player>();
        merchant.SetInventory(inventory);
    }

    protected override void OnTriggerExit2D(Collider2D collision)
    {
        base.OnTriggerExit2D(collision);
        ui.SwitchOffAllTooltips();
        ui.merchantUI.gameObject.SetActive(false);
    }
}
