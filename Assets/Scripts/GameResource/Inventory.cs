using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] int maxCapacity = 100;
    [SerializeField] private List<ItemStack> items = new();
    public IReadOnlyList<ItemStack> AllItems => items;
    private int usedCapacity = 0;

    public int MaxCapacity => maxCapacity;
    public int UsedCapacity => usedCapacity;

    public event Action<ItemStack> OnResourceAdded;
    public event Action OnResourcesChanged;
    public void AddItem(ItemStack stack)
    {
        if (stack == null || stack.item == null || stack.amount <= 0)
            return;
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].item == stack.item)
            {
                items[i].AddItem(stack.amount);

                usedCapacity += stack.item.weight * stack.amount;

                OnResourceAdded?.Invoke(stack);
                OnResourcesChanged?.Invoke();
                return;
            }
        }
        ItemStack newStack = new ItemStack();
        newStack.item = stack.item;
        newStack.amount = stack.amount;

        items.Add(newStack);
        usedCapacity += stack.item.weight * stack.amount;
        OnResourceAdded?.Invoke(stack);
        OnResourcesChanged?.Invoke();
    }

    public bool RemoveItem(ItemData item, int amount)
    {
        return RemoveItem(item, amount, true);
    }

    private bool RemoveItem(ItemData item, int amount, bool notifyChange)
    {
        if (item == null || amount <= 0)
            return false;

        for (int i = 0; i < items.Count; i++)
        {
            ItemStack stack = items[i];
            if (stack.item != null && stack.item.id == item.id)
            {
                if (amount > stack.amount)
                    return false;

                stack.RemoveItem(amount);
                usedCapacity -= stack.item.weight * amount;
                if (stack.amount <= 0)
                    items.RemoveAt(i);

                if (notifyChange)
                    OnResourcesChanged?.Invoke();
                return true;
            }
        }
        return false;
    }

    public bool HasItem(ItemData item, int amount)
    {
        return item != null && amount >= 0 && GetItemAmount(item.id) >= amount;
    }

    public bool HasItems(IReadOnlyList<ItemStack> requiredItems)
    {
        if (requiredItems == null)
            return true;

        Dictionary<string, int> requiredById = new();
        foreach (ItemStack required in requiredItems)
        {
            if (required == null || required.amount <= 0)
                continue;
            if (required.item == null || string.IsNullOrEmpty(required.item.id))
                return false;

            requiredById.TryGetValue(required.item.id, out int currentAmount);
            requiredById[required.item.id] = currentAmount + required.amount;
        }

        foreach (KeyValuePair<string, int> required in requiredById)
        {
            if (GetItemAmount(required.Key) < required.Value)
                return false;
        }

        return true;
    }

    public bool TryRemoveItems(IReadOnlyList<ItemStack> requiredItems)
    {
        if (!HasItems(requiredItems))
            return false;
        if (requiredItems == null)
            return true;

        foreach (ItemStack required in requiredItems)
        {
            if (required != null && required.item != null && required.amount > 0 &&
                !RemoveItem(required.item, required.amount, false))
                return false;
        }

        if (requiredItems.Count > 0)
            OnResourcesChanged?.Invoke();
        return true;
    }

    public int GetItemAmount(string id)
    {
        if (string.IsNullOrEmpty(id))
            return 0;

        foreach (ItemStack stack in items)
        {
            if (stack.item != null && stack.item.id == id)
            {
                return stack.amount;
            }
        }
        return 0;
    }
}
