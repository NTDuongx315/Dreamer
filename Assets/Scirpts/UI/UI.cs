using System;
using UnityEngine;

public class UI : MonoBehaviour
{
    public static UI instance;
    
    [SerializeField] private GameObject[] uiElements;
    public bool alternativeInput { get; private set; }
    private PlayerInputSet input;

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
    public UI_Options optionsUI {get; private set;}
    public UI_DeathScreen deathScreenUI {get; private set;}
    public UI_FadeScreen fadeScreenUI {get; private set;}

    #endregion
    
    private bool skillTreeEnable;
    private bool inventoryEnable;

    private void Awake()
    {
        instance = this;
        
        itemToolTip = GetComponentInChildren<UI_ItemToolTip>();
        skillToolTip = GetComponentInChildren<UI_SkillToolTip>();
        statToolTip = GetComponentInChildren<UI_StatToolTip>();
        
        skillTreeUI = GetComponentInChildren<UI_SkillTree>(true);
        inventoryUI = GetComponentInChildren<UI_Inventory>(true);
        storageUI = GetComponentInChildren<UI_Storage>(true);
        craftUI = GetComponentInChildren<UI_Craft>(true);
        merchantUI = GetComponentInChildren<UI_Merchant>(true);
        inGameUI = GetComponentInChildren<UI_InGame>(true);
        optionsUI = GetComponentInChildren<UI_Options>(true);
        deathScreenUI = GetComponentInChildren<UI_DeathScreen>(true);
        fadeScreenUI = GetComponentInChildren<UI_FadeScreen>(true);
        
        skillTreeEnable = skillTreeUI.gameObject.activeSelf;
        inventoryEnable = inventoryUI.gameObject.activeSelf;
    }

    private void Start()
    {
        skillTreeUI.UnlockDefaultSkills();
    }
    public void SetupControlUI(PlayerInputSet inputSet)
    {
        input = inputSet;
        
        input.UI.ToggleSkillTreeUI.performed += ctx => ToggleSkillTree();
        input.UI.ToggleInventoryUI.performed += ctx => ToggleInventory();

        input.UI.AlternativeInput.performed += ctx => alternativeInput = true;
        input.UI.AlternativeInput.canceled += ctx => alternativeInput = false;

        input.UI.ToggleOptionUI.performed += ctx =>
        {
            foreach (var element in uiElements)
            {
                if (element.activeSelf)
                {
                    SwitchToInGameUI();
                    return;
                }
            }

            OpenOptionUI();
        };
    }

    public void OpenDeathScreenUI()
    {
        SwitchTo(deathScreenUI.gameObject);
        input.Disable();
    }

    private void StopPlayerControls(bool stopControls) //disable player controls when any UI is open
    {
        if(stopControls)
            input.Player.Disable();
        else 
            input.Player.Enable();
    }

    private void StopPlayerControlsIfNeeded()
    {
        foreach (var element in uiElements)
        {
            if (element.activeSelf)
            {
                StopPlayerControls(true);
                return;
            }
        }
        StopPlayerControls(false);  //because the skillTreeEnable is true means gameObject active so
                                    //follow the logic of the stopPlayer function, it also means disable player input
    }

    public void ToggleSkillTree()
    {
        skillTreeUI.transform.SetAsLastSibling();
        SetToolTipsAsLastSibling();
        fadeScreenUI.gameObject.SetActive(inventoryEnable);
        
        skillTreeEnable = !skillTreeEnable;
        skillTreeUI.gameObject.SetActive(skillTreeEnable);
        HideAllTooltips();
        
        StopPlayerControlsIfNeeded();  
    }

    public void ToggleInventory()
    {
        inventoryUI.transform.SetAsLastSibling();
        SetToolTipsAsLastSibling();
        fadeScreenUI.gameObject.SetActive(inventoryEnable);
        
        inventoryEnable = !inventoryEnable;
        inventoryUI.gameObject.SetActive(inventoryEnable);
        HideAllTooltips();
        
        StopPlayerControlsIfNeeded();
    }

    public void OpenOptionUI()
    {
        HideAllTooltips();
        StopPlayerControls(true);
        SwitchTo(optionsUI.gameObject);
    }

    public void SwitchToInGameUI()
    {
        HideAllTooltips();
        StopPlayerControls(false);
        SwitchTo(inGameUI.gameObject);
        
        skillTreeEnable = false;
        inventoryEnable = false;
    }

    private void SwitchTo(GameObject objectToSwitchOn)
    {
        foreach(var element in uiElements)
            element.gameObject.SetActive(false);
        
        objectToSwitchOn.SetActive(true);
    }

    public void OpenStorageUI(bool openStorageUI)
    {
        storageUI.gameObject.SetActive(openStorageUI);
        StopPlayerControls(openStorageUI);

        if (!openStorageUI)
        {
            craftUI.gameObject.SetActive(false);
            HideAllTooltips();
        }
    }

    public void OpenMerchantUI(bool openMerchantUI)
    {
        merchantUI.gameObject.SetActive(openMerchantUI);
        StopPlayerControls(openMerchantUI);
        
        if(!merchantUI)
            HideAllTooltips();
    }
    
    public void HideAllTooltips()
    {
        itemToolTip.ShowTooltip(false, null);
        skillToolTip.ShowTooltip(false, null);
        statToolTip.ShowTooltip(false, null);
    }

    private void SetToolTipsAsLastSibling()
    {
         itemToolTip.transform.SetAsLastSibling();
         skillToolTip.transform.SetAsLastSibling();
         statToolTip.transform.SetAsLastSibling();
    }
}
