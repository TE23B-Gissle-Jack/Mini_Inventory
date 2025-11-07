using System;

namespace Inventory;

public class Consumeble : Item
{
    public int maxUses;
    public int currentUses;

    public Consumeble(string name, float weight, int uses): base(name,weight)
    {
        maxUses = uses;
    }

    public void Use(Character target)
    {
        target.hp += 10;
        currentUses++;
        if (currentUses >= maxUses)
        {
            target.inventory.items.Remove(this);    //asumes that the target is self
        }

        
    }
}
