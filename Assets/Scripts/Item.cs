
using UnityEngine;

public class Item : MonoBehaviour
{
    public ItemSO itemData;
    public int amount = 1;

    private void Start()
    {
        if (itemData == null)
            return;

        if (itemData.ItemName == "Radiation Meter")
        {
            PlayerPrefs.DeleteKey("RadiationMeterCollected");
        }
    }

    public void MarkAsCollected()
    {
        if (itemData != null &&
            itemData.ItemName == "Radiation Meter")
        {
            PlayerPrefs.SetInt("RadiationMeterCollected", 1);
            PlayerPrefs.Save();
        }
    }
}
