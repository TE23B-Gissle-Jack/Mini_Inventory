using System;

namespace Inventory;

public class Inventory
{
    public List<Item> items;

    public Inventory()
    {
        items = new List<Item>();
    }

    public void dissplay()
    {
        foreach (Item item in items)
        {
            Console.WriteLine($"{item.name}");
        }
    }
}
