using System;

namespace Inventory;

public class Character
{
    public int hp;
    public string name;
    public Inventory inventory;

    public Character(string name)
    {
        this.name = name;
        hp = 100;
        inventory = new Inventory();
    }
}
