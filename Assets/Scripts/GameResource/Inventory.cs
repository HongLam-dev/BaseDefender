using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.InputSystem.LowLevel.InputStateHistory;

public class Inventory : MonoBehaviour
{
    [SerializeField] int maxCapacity=100;
    [SerializeField] private List<ItemStack> items = new();
    public IReadOnlyList<ItemStack> AllItems => items;
    private int usedCapacity=0;

    public int MaxCapacity => maxCapacity;
    public int UsedCapacity => usedCapacity;

    public event Action<ItemStack> OnResourceAdded;
    public void AddItem(ItemStack stack)
    {
        if (stack.amount == 0)
            return;
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].item == stack.item)
            {
                items[i].AddItem(stack.amount);

                usedCapacity += stack.item.weight * stack.amount;

                OnResourceAdded?.Invoke(stack);
                return;
            }
        }
        ItemStack newStack = new ItemStack();
        newStack.item = stack.item;
        newStack.amount = stack.amount;

        items.Add(newStack);
        usedCapacity += stack.item.weight * stack.amount;
        OnResourceAdded?.Invoke(stack);
    }

    public bool RemoveItem(ItemData item, int amount)
    {

        foreach (ItemStack stack in items)
        {
            if (stack.item.id == item.id)
            {
                if(amount<=stack.amount)
                {
                    stack.RemoveItem(amount);
                    if (stack.amount <= 0)
                    {
                        items.Remove(stack);
                    }
                    usedCapacity -= stack.item.weight * stack.amount;
                    return true;
                }
                return false;
            }
        }
        return false;
    }

    public bool HasItem(ItemData item, int amount)
    {    
        return GetItemAmount(item.id)>=amount;
    }

    public int GetItemAmount(string id)
    {
        foreach (ItemStack stack in items)
        {
            if (stack.item.id == id)
            {
                return stack.amount;
            }
        }
        return 0;
    }
}