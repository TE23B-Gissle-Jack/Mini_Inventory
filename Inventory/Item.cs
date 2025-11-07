using System;

namespace Inventory;

public class Item
{
    public string name;
    public float weight;

    public Item(string name, float weight)
    {
        this.weight = weight;
        this.name = name;
    }
}
