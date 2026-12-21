using System.Text;
using TMPro;
using UnityEngine;

public class UI_ItemToolTip : UI_Tooltip
{
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI itemType;
    [SerializeField] private TextMeshProUGUI itemInfo;

    [SerializeField] private TextMeshProUGUI itemPrice;
    [SerializeField] private Transform merchnatInfo;
    //[SerializeField] private Transform inventoryInfo;

    public void ShowToolTip(bool show, RectTransform targetRect,Inventory_Item itemToShow,bool buyPrice = false,bool showMerchantInfo = false)
    {
        base.ShowTooltip(show, targetRect);

        merchnatInfo.gameObject.SetActive(showMerchantInfo);
        //inventoryInfo.gameObject.SetActive(!showMerchantInfo);

        int price = buyPrice ? itemToShow.buyPrice : Mathf.FloorToInt(itemToShow.sellPrice);
        int totalPrice = price * itemToShow.stackSize;

        string fullStackPrice = ($"Price:{price}x{itemToShow.stackSize} - {totalPrice}g.");
        string singleStackPrice = ($"Price:{price}g.");

        
        itemPrice.text = itemToShow.stackSize > 1 ? fullStackPrice : singleStackPrice;
        itemType.text = itemToShow.itemData.itemType.ToString();
        itemInfo.text = itemToShow.GetItemInfo();

        //string color = GetColorByRarity(itemToShow.itemData.itemRarity);
        //itemName.text = GetColoredText(color,itemToShow.itemData.itemName);
    }

}
