
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class InteractionPrompt : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public TMP_Text interactionText;
    public Inventory inventory;

    [Header("Settings")]
    public float interactionDistance = 4f;

    private void Update()
    {
        if (playerCamera == null || interactionText == null)
            return;

        if (inventory != null && inventory.IsInventoryOpen)
        {
            HidePrompt();
            return;
        }

        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            PlantingSpot planter =
                hit.collider.GetComponentInParent<PlantingSpot>();

            if (planter != null)
            {
                if (planter.CanHarvest)
                {
                    ShowPrompt("E - Harvest crop");
                }
                else if (!planter.IsEmpty)
                {
                    ShowPrompt(
                        "Crop growing: " +
                        Mathf.CeilToInt(planter.GrowthTimeRemaining) +
                        " seconds"
                    );
                }
                else
                {
                    ShowPrompt(
                        "T - Test soil\n" +
                        "H - Disinfect soil\n" +
                        "G - Plant seeds"
                    );
                }

                return;
            }

            Item pickup = hit.collider.GetComponentInParent<Item>();

            if (pickup != null)
            {
                string itemName = pickup.itemData != null ? pickup.itemData.ItemName : "Item";

                ShowPrompt("E - Pick up " + itemName);
                return;
            }

            EmergencyRadio radio =
                hit.collider.GetComponentInParent<EmergencyRadio>();

            if (radio != null && !radio.HasPlayed)
            {
                ShowPrompt("Y - Play recording");

                if (Keyboard.current != null &&
                    Keyboard.current.yKey.wasPressedThisFrame)
                {
                    radio.Play();
                }

                return;
            }
        }

        HidePrompt();
    }

    private void ShowPrompt(string message)
    {
        interactionText.text = message;
        interactionText.gameObject.SetActive(true);
    }

    private void HidePrompt()
    {
        interactionText.gameObject.SetActive(false);
    }
}
