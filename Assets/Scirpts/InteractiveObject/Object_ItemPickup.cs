using System;
using Unity.VisualScripting;
using UnityEngine;

public class Object_ItemPickup : MonoBehaviour
{
    private SpriteRenderer sr;
    [SerializeField] private ItemDataSO itemData;

    private void OnValidate()
    {
        if (itemData == null)
            return;
        
        sr=GetComponent<SpriteRenderer>();
        sr.sprite = itemData.spriteIcon;
        gameObject.name = "Object_ItemPickup - " + itemData.name;
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        Debug.Log("Player picked up item - " + itemData.itemName);
        Destroy(gameObject);
    }
}
