using UnityEngine;
using UnityEngine.UIElements;


[CreateAssetMenu(fileName = "itwm", menuName = "NewItem")]
public class ItemSO : ScriptableObject
{
    public string ItemName;
    public Sprite icon;
    public int maxStackSize;
    public GameObject itemPrefab;

    public GameObject handItemPrefab;
}
