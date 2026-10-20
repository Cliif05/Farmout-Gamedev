
using UnityEngine;
using UnityEngine.InputSystem;

public class PlanterInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public Inventory inventory;
    public float interactionDistance = 6f;

    private PlantingSpot currentSpot;

    private void Update()
    {
        if (playerCamera == null || inventory == null)
            return;

        if (inventory.IsInventoryOpen)
            return;

        // Ray from the centre of the screen.
        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        PlantingSpot detectedSpot = null;

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            detectedSpot =
                hit.collider.GetComponentInParent<PlantingSpot>();
        }

        currentSpot = detectedSpot;

        if (currentSpot != null)
        {
            if (inventory.selectedPlantingSpot != currentSpot)
                inventory.SelectPlantingSpot(currentSpot);

            if (Keyboard.current != null &&
                Keyboard.current.gKey.wasPressedThisFrame)
            {
                PlantSeedInCurrentSpot();
            }
        }
    }

    private void PlantSeedInCurrentSpot()
    {
        Debug.Log("G pressed. Target: " + currentSpot.name);

        if (!currentSpot.IsEmpty)
        {
            Debug.Log("This planter is already occupied: " +
                      currentSpot.name);
            return;
        }

        Slot seedSlot = FindSeedSlot();

        if (seedSlot == null)
        {
            Debug.LogWarning("No seeds found in inventory or hotbar.");
            return;
        }

        ItemSO seed = seedSlot.GetItem();

        if (currentSpot.TryPlant(seed))
        {
            seedSlot.RemoveAmount(1);

            Debug.Log("PLANTED IN: " + currentSpot.name);
        }
    }

    private Slot FindSeedSlot()
    {
        Slot[] slots = inventory.GetComponentsInChildren<Slot>(true);

        foreach (Slot slot in slots)
        {
            if (slot != null &&
                slot.HasItem() &&
                slot.GetItem() == inventory.seedItem)
            {
                return slot;
            }
        }

        return null;
    }
}

