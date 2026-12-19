using System;
using System.Collections.Generic;
using System.Text;

[Serializable]
public class ItemStack
{
    public int amount;
    public ItemData item;

    public void RemoveItem(int amount)
    {
        this.amount -= amount;
    }

    public void AddItem(int amount)
    {
        this.amount += amount;
    }
}
