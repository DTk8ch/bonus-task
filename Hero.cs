using System;

class Hero
{
    public string Name { get; set; }
    public int HP { get; set; }
    public int MaxHP { get; set; }
    public int Attack { get; set; }
    public int Defense { get; set; }

    public Inventory<Item> Inventory { get; set; }

    private Weapon? equippedWeapon;
    private Armor? equippedArmor;

    public Hero(string name, int hp, int attack, int defense, double maxInventoryWeight)
    {
        Name = name;
        HP = hp;
        MaxHP = hp;
        Attack = attack;
        Defense = defense;
        Inventory = new Inventory<Item>(maxInventoryWeight);
    }

    public void ShowStats()
    {
        Console.WriteLine($"Hero: {Name}");
        Console.WriteLine($"HP: {HP}/{MaxHP}");
        Console.WriteLine($"ATK: {Attack}");
        Console.WriteLine($"DEF: {Defense}");

        if (equippedWeapon != null)
        {
            Console.WriteLine($"Weapon: {equippedWeapon.Name}");
        }
        else
        {
            Console.WriteLine("Weapon: none");
        }

        if (equippedArmor != null)
        {
            Console.WriteLine($"Armor: {equippedArmor.Name}");
        }
        else
        {
            Console.WriteLine("Armor: none");
        }
    }

    public void ShowInventory()
    {
        Console.WriteLine($"=== Inventory of {Name} ===");

        int i = 1;
        foreach (var item in Inventory)
        {
            Console.WriteLine($"{i}. {item}");
            i++;
        }

        if (i == 1)
        {
            Console.WriteLine("Inventory is empty.");
        }

        Console.WriteLine($"Weight: {Inventory.CurrentWeight} / {Inventory.MaxWeight}");
    }

    public void UseItem(string name)
    {
        Item? item = Inventory.GetByName(name);

        if (item == null)
        {
            Console.WriteLine("Item not found.");
            return;
        }

        item.Use(this);

        if (item is Potion)
        {
            Inventory.Remove(item);
            Console.WriteLine("Potion was removed from inventory.");
        }
    }

    public void DropItem(string name)
    {
        Item? item = Inventory.GetByName(name);

        if (item == null)
        {
            Console.WriteLine("Item not found.");
            return;
        }

        if (item is Weapon)
        {
            Weapon w = (Weapon)item;

            if (equippedWeapon == w)
            {
                Attack -= w.AttackBonus;
                equippedWeapon = null;
                w.IsEquipped = false;
                Console.WriteLine($"{w.Name} was unequipped. Attack -{w.AttackBonus}");
            }
        }

        if (item is Armor)
        {
            Armor a = (Armor)item;

            if (equippedArmor == a)
            {
                Defense -= a.DefenseBonus;
                equippedArmor = null;
                a.IsEquipped = false;
                Console.WriteLine($"{a.Name} was unequipped. Defense -{a.DefenseBonus}");
            }
        }

        Inventory.Remove(item);
    }

    public void EquipWeapon(Weapon weapon)
    {
        if (equippedWeapon == weapon)
        {
            Console.WriteLine($"{weapon.Name} is already equipped.");
            return;
        }

        if (equippedWeapon != null)
        {
            Attack -= equippedWeapon.AttackBonus;
            equippedWeapon.IsEquipped = false;
            Console.WriteLine($"{equippedWeapon.Name} was unequipped.");
        }

        equippedWeapon = weapon;
        weapon.IsEquipped = true;
        Attack += weapon.AttackBonus;

        Console.WriteLine($"{Name} equipped {weapon.Name}. Attack +{weapon.AttackBonus}");
    }

    public void EquipArmor(Armor armor)
    {
        if (equippedArmor == armor)
        {
            Console.WriteLine($"{armor.Name} is already equipped.");
            return;
        }

        if (equippedArmor != null)
        {
            Defense -= equippedArmor.DefenseBonus;
            equippedArmor.IsEquipped = false;
            Console.WriteLine($"{equippedArmor.Name} was unequipped.");
        }

        equippedArmor = armor;
        armor.IsEquipped = true;
        Defense += armor.DefenseBonus;

        Console.WriteLine($"{Name} equipped {armor.Name}. Defense +{armor.DefenseBonus}");
    }
}
