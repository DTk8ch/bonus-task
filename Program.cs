using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Hero hero = new Hero("Arthur", 100, 10, 5, 20);

        List<Item> availableItems = new List<Item>();
        FillItems(availableItems);

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== MENU ===");
            Console.WriteLine("1 - Show inventory");
            Console.WriteLine("2 - Add item to inventory");
            Console.WriteLine("3 - Use item by name");
            Console.WriteLine("4 - Sort inventory by rarity");
            Console.WriteLine("5 - Show hero stats");
            Console.WriteLine("6 - Show available items");
            Console.WriteLine("7 - Drop item by name");
            Console.WriteLine("0 - Exit");
            Console.Write("Choose: ");

            string? cmd = Console.ReadLine();
            Console.WriteLine();

            if (cmd == "0")
            {
                break;
            }
            else if (cmd == "1")
            {
                hero.ShowInventory();
            }
            else if (cmd == "2")
            {
                ShowAvailableItems(availableItems);

                Console.Write("Enter item number: ");
                string? input = Console.ReadLine();

                int num;
                bool ok = int.TryParse(input, out num);

                if (!ok || num < 1 || num > availableItems.Count)
                {
                    Console.WriteLine("Wrong number.");
                }
                else
                {
                    hero.Inventory.Add(availableItems[num - 1]);
                }
            }
            else if (cmd == "3")
            {
                Console.Write("Enter item name: ");
                string? name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("Wrong name.");
                }
                else
                {
                    hero.UseItem(name);
                }
            }
            else if (cmd == "4")
            {
                hero.Inventory.SortByRarity();
                Console.WriteLine("Inventory sorted by rarity.");
            }
            else if (cmd == "5")
            {
                hero.ShowStats();
            }
            else if (cmd == "6")
            {
                ShowAvailableItems(availableItems);
            }
            else if (cmd == "7")
            {
                Console.Write("Enter item name to drop: ");
                string? name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("Wrong name.");
                }
                else
                {
                    hero.DropItem(name);
                }
            }
            else
            {
                Console.WriteLine("Wrong command.");
            }
        }
    }

    static void FillItems(List<Item> items)
    {
        items.Add(new Weapon("Dragon Sword", 3.5, Rarity.Legendary, 25));
        items.Add(new Armor("Guardian Shield", 5.0, Rarity.Rare, 15));
        items.Add(new Potion("Healing Potion", 0.5, Rarity.Common, 30));
        items.Add(new Weapon("Iron Axe", 4.0, Rarity.Common, 8));
        items.Add(new Armor("Epic Helmet", 2.0, Rarity.Epic, 10));
        items.Add(new Potion("Big Potion", 0.7, Rarity.Rare, 50));
    }

    static void ShowAvailableItems(List<Item> items)
    {
        Console.WriteLine("Available items:");

        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {items[i]}");
        }
    }
}