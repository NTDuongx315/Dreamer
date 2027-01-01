using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameData //cotains all data that needs to be saved
{
    public int gold;
    public List<Inventory_Item> itemList;
    public SerializableDict<string, int> inventory; //itemSaveId -> stackSize
    public SerializableDict<string, int> storageItems;
    public SerializableDict<string, int> storageMaterials;
    
    public SerializableDict<string, ItemType> equipedItems; //itemSaveId -> itemSlot

    public int skillPoint;
    public SerializableDict<string, bool> skillTreeUI; //skill name -> unlock status
    public SerializableDict<SkillType, SkillUpgradeType> skillUpgrade; //skill type -> upgrade type

    public SerializableDict<string, bool> unlockCheckpoints; //checkpoint id -> unlocked status
    public SerializableDict<string, Vector3> inScenePortals; //scene name -> portal position
    
    public string portaldestinationSceneName;
    public bool returnFromBase;

    public string lastScenePlayed;
    public Vector3 lastPlayerPosition;

    public GameData()
    {
        inventory = new SerializableDict<string, int>();
        storageItems = new SerializableDict<string, int>();
        storageMaterials = new SerializableDict<string, int>();
        
        equipedItems = new SerializableDict<string, ItemType>();

        skillTreeUI = new SerializableDict<string, bool>(); 
        skillUpgrade = new SerializableDict<SkillType, SkillUpgradeType>();
        
        unlockCheckpoints = new SerializableDict<string, bool>();
        inScenePortals = new SerializableDict<string, Vector3>();
    }
}
