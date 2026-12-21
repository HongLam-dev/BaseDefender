using UnityEngine;

public enum Rarity
{
    Common,
    Uncommon,
    Rare,
    Epic,
    Legendary
}
public enum StatType
{
    MaxHealth,
    AttackDamage,
    Defense,
    AttackSpeed,
    CriticalChance,
    MovementSpeed
}
[CreateAssetMenu(
    fileName = "New Item",
    menuName = "Game/Items/Item Data",
    order = 1
)]
public class ItemData : ScriptableObject
{
    public string id;
    public string itemName;
    public Sprite icon;
    public string description;
    public int weight=1;
    public int basePrice;
    public Rarity rarity;

    [Header("Equipment")]
    public bool canBeEquipped;
    public ItemStat[] stats;
}
[System.Serializable]
public class ItemStat
{
    public StatType statType;
    public float value;
}