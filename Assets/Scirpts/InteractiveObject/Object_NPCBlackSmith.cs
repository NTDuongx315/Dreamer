using System;
using UnityEngine;

public class Object_NPCBlackSmith : Object_NPC, IInteractable
{
    private Animator anim;
    private Inventory_Player inventory;
    private Inventory_Storage storage;
    
    protected override void Awake()
    {
        base.Awake();
        storage = GetComponent<Inventory_Storage>();
        anim = GetComponentInChildren<Animator>();
        anim.SetBool("isBlackSmith", true);
    }
    
    public void Interact()
    {
        ui.storageUI.SetupStorageUI(storage);
        ui.craftUI.SetupCraftUI(storage);
        //ui.storageUI.gameObject.SetActive(true);
        ui.craftUI.gameObject.SetActive(true);
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        inventory = player.GetComponent<Inventory_Player>();
        storage.SetInventory(inventory); //phải hiểu rõ 1 cái đó là player_inventory ở inventory và player_inventory ở storage là 2
        // cái khác nhau mặc dù nó vẫn sẽ update liên tục nếu 1 trong 2 thay đổi gì đó.
        // storage.SetupInventory(inventory) ở đaya nghĩ là khi mà người chơi đi tới vùng có thể tương tác thì storage sẽ trực tiếp
        // lấy player_inventory từ inventory, không phải copy mà là lấy reference từ nó và truyền vào trong player_inventory ở storage.
    }

    protected override void OnTriggerExit2D(Collider2D collision)
    {
        base.OnTriggerExit2D(collision);
        ui.SwitchOffAllTooltips();
        ui.storageUI.gameObject.SetActive(false);
        ui.craftUI.gameObject.SetActive(false);
    }
}
