using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_CraftPreviewMaterialSlot : MonoBehaviour
{
    [SerializeField] private Image materialIcon;
    [SerializeField] private TextMeshProUGUI materialName;

    public void SetupMaterialSlot(ItemDataSO itemData, int availableAmount, int requiredAmount)
    {
        materialIcon.sprite=itemData.itemIcon;
        materialName.text = itemData.itemName + " - " + availableAmount +  "/" + requiredAmount;
        
    }
}
