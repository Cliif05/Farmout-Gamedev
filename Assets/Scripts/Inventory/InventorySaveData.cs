
using UnityEngine;
using System.Collections.Generic;

public static class InventorySaveData
{
    [System.Serializable]
    public class SavedSlot
    {
        public ItemSO item;
        public int amount;
    }

    public static List<SavedSlot> savedSlots = new List<SavedSlot>();
}
