using System;
using UnityEngine;

public class UI : MonoBehaviour
{

    #region UI Component
    public UI_SkillToolTip skillToolTip {get; private set;}
    public UI_ItemToolTip itemToolTip {get; private set;}
    public UI_StatToolTip statToolTip {get; private set;}
    
    public UI_SkillTree skillTreeUI {get; private set;}
    public UI_Inventory inventoryUI {get; private set;}
    
    public UI_Storage storageUI {get; private set;}
    
    public UI_Craft craftUI {get; private set;}
    
    public UI_Merchant merchantUI {get; private set;}
    public UI_InGame inGameUI {get; private set;}

    #endregion
    
    private bool skillTreeEnable;
    private bool inventoryEnable;

    private void Awake()
    {
        itemToolTip = GetComponentInChildren<UI_ItemToolTip>();
        skillToolTip = GetComponentInChildren<UI_SkillToolTip>();
        statToolTip = GetComponentInChildren<UI_StatToolTip>();
        
        skillTreeUI = GetComponentInChildren<UI_SkillTree>(true);
        inventoryUI = GetComponentInChildren<UI_Inventory>(true);
        storageUI = GetComponentInChildren<UI_Storage>(true);
        craftUI = GetComponentInChildren<UI_Craft>(true);
        merchantUI = GetComponentInChildren<UI_Merchant>(true);
        inGameUI = GetComponentInChildren<UI_InGame>(true);
        
        skillTreeEnable = skillTreeUI.gameObject.activeSelf;
        inventoryEnable = inventoryUI.gameObject.activeSelf;
    }

    private void Start()
    {
        skillTreeUI.UnlockDefaultSkills();
    }

    public void SwitchOffAllTooltips()
    {
        itemToolTip.ShowTooltip(false, null);
        skillToolTip.ShowTooltip(false, null);
        statToolTip.ShowTooltip(false, null);
    }

    public void ToggleSkillTree()
    {
        skillTreeEnable = !skillTreeEnable;
        skillTreeUI.gameObject.SetActive(skillTreeEnable);
        skillToolTip.ShowTooltip(false,null);
    }

    public void ToggleInventory()
    {
        inventoryEnable = !inventoryEnable;
        inventoryUI.gameObject.SetActive(inventoryEnable);
        itemToolTip.ShowTooltip(false,null);
        statToolTip.ShowTooltip(false,null);
    }
}
