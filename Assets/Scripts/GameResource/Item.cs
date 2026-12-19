using UnityEngine;

public enum Rarity
{
    Common,
    Uncommon,
    Rare,
    Epic,
    Legendary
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

    public Rarity rarity;
}