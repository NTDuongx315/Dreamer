using UnityEngine;

public class Object_NPCMerchant : Object_NPC, IInteractable
{
    public void Interact()
    {
        Debug.Log("open merchant shop");
    }
}
