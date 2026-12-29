using System;
using UnityEngine;

public class Object_Checkpoint : MonoBehaviour, ISaveable
{
    private Object_Checkpoint[] allCheckpoints;
    private Animator anim;

    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        allCheckpoints= FindObjectsByType<Object_Checkpoint>(FindObjectsSortMode.None);
    }
    
    public void ActivateCheckpoint(bool activate)
    {
        anim.SetBool("isActive", activate);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        foreach (var checkpoint in allCheckpoints)
            checkpoint.ActivateCheckpoint(false);
        
        //save positions to save manager.
        SaveManager.instance.GetGameData().savedCheckpoint = transform.position;
        ActivateCheckpoint(true);
    }

    public void LoadData(GameData data)
    {
        bool active = data.savedCheckpoint == transform.position;
        ActivateCheckpoint(active);
        
        if(active)
            Player.instance.TeleportPlayer(transform.position);
    }

    public void SaveData(ref GameData data)
    {
        
    }
}
