
using UnityEngine;

public class PlantingSpot : MonoBehaviour
{
    [Header("Plant Settings")]
    public Transform plantPoint;
    public GameObject plantPrefab;
    public ItemSO plantedItem;
    public ItemSO harvestItem;

    [Header("Growth Settings")]
    public float growthDuration = 30f;

    [Header("Radiation Testing")]
    public bool isInfected = true;
    public bool hasBeenScanned = false;

    private GameObject spawnedCrop;
    private float growthStartTime;

    public bool IsEmpty => plantedItem == null;

    public bool CanHarvest =>
        !IsEmpty &&
        Time.time >= growthStartTime + growthDuration;

    public float GrowthTimeRemaining =>
        IsEmpty ? 0f :
        Mathf.Max(0f, growthDuration - (Time.time - growthStartTime));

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
        growthStartTime = Time.time;

        Transform target = plantPoint != null
            ? plantPoint
            : transform;

        if (plantPrefab != null)
        {
            spawnedCrop = Instantiate(
                plantPrefab,
                target.position,
                target.rotation,
                transform
            );
        }

        Debug.Log("Planted in: " + gameObject.name);
        return true;
    }

    public bool TryHarvest(Inventory inventory)
    {
        if (!CanHarvest)
        {
            Debug.Log("The crop is not ready to harvest yet!");
            return false;
        }

        if (inventory == null || harvestItem == null)
        {
            Debug.LogWarning(
                "Missing Inventory or Harvest Item on " + gameObject.name
            );
            return false;
        }

        inventory.AddItem(harvestItem, 1);

        if (spawnedCrop != null)
            Destroy(spawnedCrop);

        spawnedCrop = null;
        plantedItem = null;

      
        isInfected = true;
        hasBeenScanned = false;

        Debug.Log("Harvested crop from: " + gameObject.name);

        return true;
    }
}
