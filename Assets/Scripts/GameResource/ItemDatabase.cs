using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "ItemDatabase",
    menuName = "Game/Items/Item Database"
)]
public class ItemDatabase : ScriptableObject
{
    [SerializeField] private List<ItemData> items = new();

    private Dictionary<string, ItemData> itemLookup;

    public IReadOnlyList<ItemData> Items => items;

    private void OnEnable()
    {
        InitializeLookup();
    }

    private void InitializeLookup()
    {
        itemLookup = new Dictionary<string, ItemData>();

        foreach (ItemData item in items)
        {
            if (item == null || string.IsNullOrEmpty(item.id))
                continue;

            if (itemLookup.ContainsKey(item.id))
            {
                Debug.LogWarning($"Duplicate item ID: {item.id}", this);
                continue;
            }

            itemLookup.Add(item.id, item);
        }
    }

    public ItemData GetItem(string id)
    {
        if (itemLookup == null)
            InitializeLookup();

        itemLookup.TryGetValue(id, out ItemData item);
        return item;
    }

    public bool Contains(string id)
    {
        if (itemLookup == null)
            InitializeLookup();

        return itemLookup.ContainsKey(id);
    }
}