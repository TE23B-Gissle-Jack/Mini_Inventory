using System;

namespace Inventory;

public class Wepon : Item
{
    public int minDamage;
    public int maxDamage;

    public Wepon(string name, float weight, int maxDamage, int minDamage): base(name,weight)
    {
        this.maxDamage = maxDamage;
        this.minDamage = minDamage;
    }

    public int Attack()
    {
        int dmg = Random.Shared.Next(minDamage, maxDamage);
        return dmg;
    }
}
