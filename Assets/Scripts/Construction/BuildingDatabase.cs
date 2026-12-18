using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BuildingDatabase", menuName = "Game/Building Database")]
public class BuildingDatabase : ScriptableObject
{
    [SerializeField] private List<BuildingData> buildings;

    public IReadOnlyList<BuildingData> Buildings => buildings;

    public List<BuildingData> GetBuildingsByCategory(BuildingCategory category)
    {
        return buildings.FindAll(building => building.Category == category);
    }
}