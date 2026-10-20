using UnityEngine;

public class PlantingSpot : MonoBehaviour
{
    public Transform plantPoint;
    public GameObject plantPrefab;
    public ItemSO plantedItem;

    public bool IsEmpty => plantedItem == null;

    public bool TryPlant(ItemSO item)
    {
        if (item == null || !IsEmpty)
            return false;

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