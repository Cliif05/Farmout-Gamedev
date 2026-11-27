
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlanterInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public Inventory inventory;
    public float interactionDistance = 6f;

    [Header("Radiation UI")]
    public GameObject radiationPanel;
    public TMP_Text radiationText;
    public float messageDuration = 3f;

    [Header("Story Dialogue")]
    public RadiationDiscoveryDialogue discoveryDialogue;
    public FirstPlantDialogue firstPlantDialogue;

    [Header("Disinfectant")]
    public ItemSO disinfectantItem;

    private bool discoveryDialogueTriggered = false;
    private PlantingSpot currentSpot;
    private float messageTimer;
    private bool waitingForDiscoveryDialogue = false;

    private void Start()
    {
        if (radiationPanel != null)
            radiationPanel.SetActive(false);
    }

    private void Update()
    {
        if (playerCamera == null || inventory == null)
            return;

        if (inventory.IsInventoryOpen)
            return;

        if (radiationPanel != null && radiationPanel.activeSelf)
        {
            messageTimer -= Time.deltaTime;

            if (messageTimer <= 0f)
            {
                radiationPanel.SetActive(false);

                if (waitingForDiscoveryDialogue)
                {
                    waitingForDiscoveryDialogue = false;

                    if (discoveryDialogue != null)
                        discoveryDialogue.StartDiscoveryDialogue();
                }
            }
        }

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

        if (currentSpot == null)
            return;

        if (inventory.selectedPlantingSpot != currentSpot)
            inventory.SelectPlantingSpot(currentSpot);

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame &&
            currentSpot.CanHarvest)
        {
            currentSpot.TryHarvest(inventory);
            return;
        }

        if (Keyboard.current.tKey.wasPressedThisFrame)
            TestCurrentSoil();

        if (Keyboard.current.gKey.wasPressedThisFrame)
            PlantSeedInCurrentSpot();

        if (Keyboard.current.hKey.wasPressedThisFrame)
            DisinfectCurrentSoil();
    }


    private void TestCurrentSoil()
    {
    
    if (currentSpot.hasBeenScanned)
    {
        return;
    }

    if (inventory.radiationMeter == null ||
        !HasItem(inventory.radiationMeter))
    {
        ShowRadiationMessage("You need a Radiation Meter!");
        return;
    }

    bool infected = currentSpot.ScanSoil();

    if (infected)
    {
        ShowRadiationMessage("WARNING: RADIATION DETECTED");

        if (!discoveryDialogueTriggered &&
            discoveryDialogue != null)
        {
            discoveryDialogueTriggered = true;
            waitingForDiscoveryDialogue = true;
        }
    }
    else
    {
        ShowRadiationMessage("NO RADIATION DETECTED");
    }
}


    private void DisinfectCurrentSoil()
    {
        if (!currentSpot.IsEmpty)
        {
            ShowRadiationMessage(
                "Remove the crop before treating this soil!"
            );
            return;
        }

        if (disinfectantItem == null ||
            !HasItem(disinfectantItem))
        {
            ShowRadiationMessage("You need Disinfectant!");
            return;
        }

        if (!currentSpot.isInfected)
        {
            ShowRadiationMessage("This soil is already safe!");
            return;
        }

        Slot disinfectantSlot = FindItemSlot(disinfectantItem);

        if (disinfectantSlot == null)
            return;

        bool treatmentSuccessful = Random.value < 0.6f;

        currentSpot.isInfected = !treatmentSuccessful;
        currentSpot.hasBeenScanned = false;

        disinfectantSlot.RemoveAmount(1);

        ShowRadiationMessage(
            "Treatment complete! Test the soil again."
        );

        Debug.Log(
            currentSpot.name + " treatment result: " +
            (treatmentSuccessful ? "SAFE" : "STILL INFECTED")
        );
    }

    private void PlantSeedInCurrentSpot()
    {
        if (!currentSpot.IsEmpty)
        {
            Debug.Log("This planter is already occupied.");
            return;
        }

        Slot seedSlot = FindItemSlot(inventory.seedItem);

        if (seedSlot == null)
        {
            Debug.LogWarning("No seeds found in inventory.");
            return;
        }

        ItemSO seed = seedSlot.GetItem();

        if (currentSpot.TryPlant(seed))
        {
            seedSlot.RemoveAmount(1);

            Debug.Log("PLANTED IN: " + currentSpot.name);

          
            if (firstPlantDialogue != null)
                firstPlantDialogue.StartDialogue();
        }
    }

    private bool HasItem(ItemSO item)
    {
        return FindItemSlot(item) != null;
    }

    private Slot FindItemSlot(ItemSO item)
    {
        if (item == null)
            return null;

        Slot[] slots = inventory.GetComponentsInChildren<Slot>(true);

        foreach (Slot slot in slots)
        {
            if (slot != null &&
                slot.HasItem() &&
                slot.GetItem() == item)
            {
                return slot;
            }
        }

        return null;
    }

    private void ShowRadiationMessage(string message)
    {
        if (radiationPanel == null || radiationText == null)
        {
            Debug.LogWarning("Radiation UI references are missing.");
            return;
        }

        radiationText.text = message;
        radiationPanel.SetActive(true);
        messageTimer = messageDuration;
    }
}
