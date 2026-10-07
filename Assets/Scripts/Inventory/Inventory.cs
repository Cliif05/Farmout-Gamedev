using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{
    public ItemSO seedItem;
    //public ItemSO AxeItem;

    public GameObject hotbarObj;
    public GameObject inventorySlotParent;
    public GameObject container;

    private List<Slot> inventorySlots = new List<Slot>();
    private List<Slot> hotBarSlots = new List<Slot>();
    private List<Slot> allSlots = new List<Slot>();

    private void Awake()
    {
        inventorySlots.AddRange(
        inventorySlotParent.GetComponentsInChildren<Slot>());

        hotBarSlots.AddRange(
        hotbarObj.GetComponentsInChildren<Slot>());

        allSlots.AddRange(inventorySlots);
        allSlots.AddRange(hotBarSlots);

        // Make sure inventory starts closed
        container.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            Debug.Log("TAB PRESSED by " + gameObject.name);

            container.SetActive(!container.activeSelf);

            if (container.activeSelf)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;

                Debug.Log("INVENTORY OPEN");
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;

                Debug.Log("INVENTORY CLOSED");
            }
        }

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            AddItem(seedItem, 3);
        }

        /*if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            AddItem(AxeItem, 1);
        }*/
    }

    private void ToggleInventory()
    {
        bool inventoryIsOpen = !container.activeSelf;

        container.SetActive(inventoryIsOpen);

        if (inventoryIsOpen)
        {
            // Inventory opened
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            // Inventory closed
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void AddItem(ItemSO itemToAdd, int amount)
    {
        int remaining = amount;

        // First try to add to existing stacks
        foreach (Slot slot in allSlots)
        {
            if (slot.HasItem() && slot.GetItem() == itemToAdd)
            {
                int currentAmount = slot.GetAmount();
                int maxStack = itemToAdd.maxStackSize;

                if (currentAmount < maxStack)
                {
                    int spaceLeft = maxStack - currentAmount;
                    int amountToAdd = Mathf.Min(spaceLeft, remaining);

                    slot.SetItem(itemToAdd, currentAmount + amountToAdd);

                    remaining -= amountToAdd;

                    if (remaining <= 0)
                        return;
                }
            }
        }

        // Then find empty slots
        foreach (Slot slot in allSlots)
        {
            if (!slot.HasItem())
            {
                int amountToPlace = Mathf.Min(itemToAdd.maxStackSize,remaining);

                slot.SetItem(itemToAdd, amountToPlace);

                remaining -= amountToPlace;

                if (remaining <= 0)
                    return;
            }
        }

        // Inventory was full
        if (remaining > 0)
        {
            Debug.Log("Inventory is full, could not add " + remaining+ " of "+ itemToAdd.ItemName);
        }
    }
}