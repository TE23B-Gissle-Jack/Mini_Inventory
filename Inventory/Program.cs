using Inventory;

Character nilo = new Character("Nilo");
nilo.inventory.items.Add(new Wepon("Sword", 10, 30, 50));
nilo.inventory.items.Add(new Armour("Chestplate", 30, 0.3f));
nilo.inventory.items.Add(new Consumeble("Apple", 2, 3));
nilo.inventory.items.Add(new Item("Gear", 5));

nilo.inventory.dissplay();
Console.WriteLine("HP-"+nilo.hp);
Console.ReadLine();



Consumeble apple = (Consumeble)nilo.inventory.items.Find(item => item.GetType() == typeof(Consumeble));
apple.Use(nilo);
apple.Use(nilo);
apple.Use(nilo);

nilo.inventory.dissplay();
Console.WriteLine("HP-"+nilo.hp);

Console.ReadLine();