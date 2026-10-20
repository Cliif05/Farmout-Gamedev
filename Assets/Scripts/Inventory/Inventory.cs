
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.UI;


public class Inventory : MonoBehaviour
{
    public Camera worldCamera;
    public ItemSO seedItem;

  
    public PlantingSpot selectedPlantingSpot;
    private PlantingSpot lockedPlantingSpot;

    public bool IsInventoryOpen =>
    container != null && container.activeSelf;


    public GameObject hotbarObj;
    public GameObject inventorySlotParent;
    public GameObject container;
    public Image dragIcon;

    private List<Slot> inventorySlots = new List<Slot>();
    private List<Slot> hotBarSlots = new List<Slot>();
    private List<Slot> allSlots = new List<Slot>();

    [HideInInspector] public Slot draggedSlot;
    [HideInInspector] public bool droppedOnSlot;

    private bool isDragging;

    private void Awake()
    {
        if (inventorySlotParent != null)
        {
            inventorySlots.AddRange(
                inventorySlotParent.GetComponentsInChildren<Slot>(true));
        }

        if (hotbarObj != null)
        {
            hotBarSlots.AddRange(
                hotbarObj.GetComponentsInChildren<Slot>(true));
        }

        allSlots.AddRange(inventorySlots);
        allSlots.AddRange(hotBarSlots);

        foreach (Slot slot in allSlots)
        {
            if (slot != null)
                slot.inventory = this;
        }

        if (container != null)
            container.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (dragIcon != null)
        {
            dragIcon.enabled = false;
            dragIcon.raycastTarget = false;
        }
    }


   

    private void Update()
    {
        if (Keyboard.current != null)
        {
            if (Keyboard.current.tabKey.wasPressedThisFrame)
                ToggleInventory();

            if (Keyboard.current.rKey.wasPressedThisFrame)
                AddItem(seedItem, 3);
        }

        if (container == null || !container.activeSelf)
            return;

        StartDrag();
        EndDrag();
        UpdateDragItemPosition();
    }

    private void ToggleInventory()
    {
        bool open = !container.activeSelf;
        container.SetActive(open);

        Cursor.lockState = open
            ? CursorLockMode.None
            : CursorLockMode.Locked;

        Cursor.visible = open;

        if (!open && isDragging)
            CancelDrag();
    }

    public void AddItem(ItemSO itemToAdd, int amount)
    {
        if (itemToAdd == null || amount <= 0)
            return;

        int remaining = amount;

        // Add to matching stacks first.
        foreach (Slot slot in allSlots)
        {
            if (slot == null || !slot.HasItem() ||
                slot.GetItem() != itemToAdd)
                continue;

            int space = itemToAdd.maxStackSize - slot.GetAmount();
            int moved = Mathf.Min(space, remaining);

            if (moved > 0)
            {
                slot.AddAmount(moved);
                remaining -= moved;
            }

            if (remaining <= 0)
                return;
        }

        // Then use empty slots.
        foreach (Slot slot in allSlots)
        {
            if (slot == null || slot.HasItem())
                continue;

            int moved = Mathf.Min(
                itemToAdd.maxStackSize, remaining);

            slot.SetItem(itemToAdd, moved);
            remaining -= moved;

            if (remaining <= 0)
                return;
        }

        if (remaining > 0)
        {
            Debug.Log("Inventory full. Could not add " +
                      remaining + " of " + itemToAdd.ItemName);
        }
    }

    private void StartDrag()
{
    if (Mouse.current == null ||
        !Mouse.current.leftButton.wasPressedThisFrame)
        return;

    if (dragIcon == null)
    {
        Debug.LogWarning("Drag Icon is missing.");
        return;
    }

    Slot hovered = GetHoveredSlot();

    if (hovered == null || !hovered.HasItem())
        return;

    draggedSlot = hovered;
    isDragging = true;
    droppedOnSlot = false;

    // Lock the currently selected planter for this drag.
    lockedPlantingSpot = selectedPlantingSpot;

    Debug.Log(lockedPlantingSpot != null
        ? "Drag target locked: " + lockedPlantingSpot.name
        : "WARNING: No planter selected when drag started.");

    dragIcon.sprite = hovered.GetItem().icon;
    dragIcon.color = new Color(1f, 1f, 1f, 0.7f);
    dragIcon.enabled = true;
    dragIcon.raycastTarget = false;
    dragIcon.transform.SetAsLastSibling();
}

    private void EndDrag()
    {
        if (Mouse.current == null ||
            !Mouse.current.leftButton.wasReleasedThisFrame ||
            !isDragging)
            return;

        Slot from = draggedSlot;
        Slot hovered = GetHoveredSlot();

        if (hovered != null)
        {
            droppedOnSlot = true;
            HandleDrop(from, hovered);
        }
        else
        {
            TryPlantAtPosition(Mouse.current.position.ReadValue());
        }

        CancelDrag();
    }

    private void CancelDrag()
    {
        if (dragIcon != null)
        dragIcon.enabled = false;

        draggedSlot = null;
        lockedPlantingSpot = null;
        isDragging = false;
        droppedOnSlot = false;
    }

    private Slot GetHoveredSlot()
    {
        foreach (Slot slot in allSlots)
        {
            if (slot != null && slot.hovering)
                return slot;
        }

        return null;
    }

    private void HandleDrop(Slot from, Slot to)
    {
        if (from == null || to == null ||
            from == to || !from.HasItem())
            return;

        ItemSO sourceItem = from.GetItem();
        int sourceAmount = from.GetAmount();

        // Merge matching stacks.
        if (to.HasItem() && to.GetItem() == sourceItem)
        {
            int space = sourceItem.maxStackSize - to.GetAmount();
            int moved = Mathf.Min(space, sourceAmount);

            if (moved > 0)
            {
                to.AddAmount(moved);
                from.RemoveAmount(moved);
            }

            return;
        }

        // Swap different items.
        if (to.HasItem())
        {
            ItemSO targetItem = to.GetItem();
            int targetAmount = to.GetAmount();

            to.SetItem(sourceItem, sourceAmount);
            from.SetItem(targetItem, targetAmount);
            return;
        }

        // Move into an empty slot.
        to.SetItem(sourceItem, sourceAmount);
        from.ClearSlot();
    }

    public bool TryPlantAtPosition(Vector2 screenPosition)
    {
    if (draggedSlot == null || !draggedSlot.HasItem())
        return false;

    if (lockedPlantingSpot == null)
    {
        Debug.LogWarning(
            "Planting failed: no planter was selected when dragging started.");
        return false;
    }

    if (!lockedPlantingSpot.IsEmpty)
    {
        Debug.LogWarning(
            "Planting failed: " + lockedPlantingSpot.name +
            " is already occupied.");
        return false;
    }

    ItemSO item = draggedSlot.GetItem();

    if (lockedPlantingSpot.TryPlant(item))
    {
        draggedSlot.RemoveAmount(1);
        Debug.Log("Successfully planted in: " + lockedPlantingSpot.name);
        return true;
    }

    Debug.LogWarning("TryPlant failed for " + lockedPlantingSpot.name);
    return false;
    }

    public void UpdateDragItemPosition()
    {
        if (isDragging && dragIcon != null && Mouse.current != null)
        {
            dragIcon.transform.position =
                Mouse.current.position.ReadValue();
        }
    }

    // Call this from your interaction system when a planter is targeted.
   public void SelectPlantingSpot(PlantingSpot spot)
    {
    selectedPlantingSpot = spot;

    if (spot != null)
        Debug.Log("Inventory selected planter: " + spot.name);
    }
    // Call this when the player is no longer targeting a planter.
   public void ClearSelectedPlantingSpot(PlantingSpot spot)
{
    // Keep the selected planter until another planter is selected.
    // This allows the player to move the mouse to the inventory.
}
}
