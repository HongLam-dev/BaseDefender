using UnityEngine;

public class BuildingData : ScriptableObject
{
    public GameObject prefab;
    public string buildingName;
    public Sprite icon;
    public BuildingCategory category;
    public int workLoad;
    public ItemStack[] requiredResources;

    public string Description;
}