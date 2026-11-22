
using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Slot : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    public bool hovering;
    public int itemAmount;
    public Image iconImage;
    public TextMeshProUGUI amountTxt;
    public Inventory inventory;

    private ItemSO heldItem;

    private void Awake()
    {
        Transform icon = transform.Find("Icon");
        Transform amount = transform.Find("AmountTxt");

        if (icon != null)
            iconImage = icon.GetComponent<Image>();

        if (amount != null)
            amountTxt = amount.GetComponent<TextMeshProUGUI>();

        if (iconImage == null)
            Debug.LogError("Missing Icon Image on slot: " + gameObject.name);

        if (amountTxt == null)
            Debug.LogError("Missing AmountTxt on slot: " + gameObject.name);

        if (iconImage != null)
            iconImage.raycastTarget = false;

        if (amountTxt != null)
            amountTxt.raycastTarget = false;

        UpdateSlot();
    }

    public ItemSO GetItem() => heldItem;

    public int GetAmount() => itemAmount;

    public void SetItem(ItemSO item, int amount = 1)
    {
        heldItem = item;
        itemAmount = item != null ? amount : 0;
        UpdateSlot();
    }

    public void UpdateSlot()
    {
        bool hasItem = heldItem != null && itemAmount > 0;

        if (!hasItem)
        {
            heldItem = null;
            itemAmount = 0;
        }

        if (iconImage == null || amountTxt == null)
            return;

        iconImage.enabled = hasItem;
        iconImage.sprite = hasItem ? heldItem.icon : null;

        amountTxt.text = hasItem && itemAmount > 1
            ? itemAmount.ToString()
            : "";
    }

    public int AddAmount(int amountToAdd)
    {
        itemAmount += amountToAdd;
        UpdateSlot();
        return itemAmount;
    }

    public int RemoveAmount(int amountToRemove)
    {
        itemAmount -= amountToRemove;

        if (itemAmount <= 0)
            ClearSlot();
        else
            UpdateSlot();

        return itemAmount;
    }

    public void ClearSlot()
    {
        heldItem = null;
        itemAmount = 0;
        UpdateSlot();
    }

    public bool HasItem()
    {
        return heldItem != null && itemAmount > 0;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovering = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovering = false;
    }
}
