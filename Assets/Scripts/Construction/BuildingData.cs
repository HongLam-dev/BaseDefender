using UnityEngine;

[System.Serializable]
public struct BuildingFootprint
{
    public Vector2 size;
}

public class BuildingData : ScriptableObject
{
    public GameObject prefab;
    public string buildingName;
    public Sprite icon;
    public BuildingCategory Category;
    public int workLoad;
    public ItemStack[] requiredResources;
    public BuildingFootprint footprint;
    public string Description;
}

