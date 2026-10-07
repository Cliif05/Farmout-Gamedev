using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInventory : MonoBehaviour
{
    private Item nearbyItem;
    private Inventory inventory;

    private void Awake()
    {
        inventory = GetComponent<Inventory>();

        if (inventory == null)
        {
            Debug.LogError("PlayerInventory: Inventory component not found!");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Item item = other.GetComponent<Item>();

        if (item != null)
        {
            nearbyItem = item;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Item item = other.GetComponent<Item>();

        if (item != null && item == nearbyItem)
        {
            nearbyItem = null;
        }
    }

    private void Update()
    {
        if (nearbyItem != null)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                PickUpItem();
            }
        }
    }

    private void PickUpItem()
    {
        if (inventory == null)
        {
            return;
        }

        if (nearbyItem == null)
        {
            return;
        }

        if (nearbyItem.itemData == null)
        {
            Debug.LogError("Pickup has no ItemSO assigned: " + nearbyItem.gameObject.name);

            return;
        }

        inventory.AddItem(nearbyItem.itemData,nearbyItem.amount);

        Debug.Log("Picked Up: " + nearbyItem.itemData.ItemName + " x" + nearbyItem.amount);

        Destroy(nearbyItem.gameObject);

        nearbyItem = null;
    }
}