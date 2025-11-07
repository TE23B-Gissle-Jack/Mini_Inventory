using System;

namespace Inventory;

public class Armour: Item
{
    public float protection;

    public Armour(string name, float weight, float protection): base(name,weight)
    {
        this.protection = protection;
    }
}
