using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public List<string> inventory = new List<string>();
    private Item nearbyItem;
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
            inventory.Add(nearbyItem.itemName);
            Debug.Log("Picked Up: " + nearbyItem.itemName);
            Destroy(nearbyItem.gameObject);
            nearbyItem = null;
        }       
    }
}
