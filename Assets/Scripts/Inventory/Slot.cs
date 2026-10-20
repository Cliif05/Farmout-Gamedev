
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
        iconImage = transform.GetChild(0).GetComponent<Image>();
        amountTxt = transform.GetChild(1).GetComponent<TextMeshProUGUI>();

        // Children should not intercept pointer events.
        iconImage.raycastTarget = false;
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
