
using UnityEngine;
using TMPro;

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
                ShowPrompt("T - Test soil\nG - Plant seeds");
                return;
            }

            Item pickup =
                hit.collider.GetComponentInParent<Item>();

            if (pickup != null)
            {
                ShowPrompt("E - Pick up");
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
