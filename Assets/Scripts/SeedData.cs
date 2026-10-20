using UnityEngine;

[CreateAssetMenu(menuName = "Garden/Seed")]
public class SeedData : ScriptableObject
{
    public string seedName;
    public Sprite icon;
    public GameObject plantPrefab;
}