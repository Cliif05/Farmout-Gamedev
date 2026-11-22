
using UnityEngine;

public class PlantingSpot : MonoBehaviour
{
    public Transform plantPoint;
    public GameObject plantPrefab;
    public ItemSO plantedItem;

    [Header("Radiation Testing")]
    public bool isInfected = true;
    public bool hasBeenScanned = false;

    public bool IsEmpty => plantedItem == null;

    public bool ScanSoil()
    {
        hasBeenScanned = true;

        Debug.Log(
            gameObject.name + " test result: " +
            (isInfected ? "INFECTED" : "NOT INFECTED")
        );

        return isInfected;
    }

    public bool TryPlant(ItemSO item)
    {
        if (item == null || !IsEmpty)
            return false;

        if (!hasBeenScanned)
        {
            Debug.Log("Test this soil before planting!");
            return false;
        }

        if (isInfected)
        {
            Debug.Log("Cannot plant: soil is infected!");
            return false;
        }

        plantedItem = item;

        Transform target = plantPoint != null
            ? plantPoint
            : transform;

        if (plantPrefab != null)
        {
            Instantiate(
                plantPrefab,
                target.position,
                target.rotation
            );
        }

        Debug.Log("Planted in: " + gameObject.name);
        return true;
    }
}
