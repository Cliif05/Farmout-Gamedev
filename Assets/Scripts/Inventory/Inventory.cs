using UnityEngine;
using System.Collections.Generic;
using System.ComponentModel;

public class Inventory : MonoBehaviour
{
    public ItemSO seedItem;
    public ItemSO AxeItem;
    public GameObject hotbarObj;
    public GameObject inventorySlotParent;
    public GameObject container;

    private List<Slot> inventorySlots = new List<Slot>();
    private List<Slot> hotBarSlots = new List<Slot>();
    private List<Slot> allSlots = new List<Slot>();

    private void Awake()
    {
        inventorySlots.AddRange(inventorySlotParent.GetComponentsInChildren<Slot>());
        hotBarSlots.AddRange(hotbarObj.GetComponentsInChildren<Slot>());
        allSlots.AddRange(inventorySlots);
        allSlots.AddRange(hotBarSlots);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            AddItem(seedItem, 3);
        }
        else if (Input.GetKeyDown(KeyCode.G))
        {
            AddItem(AxeItem, 1);
        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            container.SetActive(!container.activeInHierarchy);
            Cursor.lockState = Cursor.lockState == CursorLockMode.Locked ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = !Cursor.visible;
        }
    }

    public void AddItem(ItemSO itemToAdd, int amount)
    {
        int remaining = amount;
        foreach (Slot slot in allSlots)
        {
            if(slot.hasItem() && slot.GetItem() == itemToAdd)
            {
                int currentAmount = slot.GetAmount();
                int maxStack = itemToAdd.maxStackSize;

                if(currentAmount <  maxStack)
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

            foreach (Slot slot in allSlots)
            {
                if(!slot.hasItem())
                {
                    int amountToPlace = Mathf.Min(itemToAdd.maxStackSize, remaining);
                    slot.SetItem(itemToAdd, amountToPlace);
                    remaining -= amountToPlace;

                    if (remaining <= 0)
                        return;
                }
            }

            if(remaining > 0)
            {
                Debug.Log("Inventory is full, could not add " + remaining + " of " + itemToAdd.ItemName);
            }
    }
}
