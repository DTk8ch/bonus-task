class Potion : Item
{
    public int HealAmount { get; set; }

    public Potion(string name, double weight, Rarity rarity, int healAmount)
        : base(name, weight, rarity)
    {
        HealAmount = healAmount;
    }

    public override void Use(Hero hero)
    {
        int oldHp = hero.HP;
        hero.HP += HealAmount;

        if (hero.HP > hero.MaxHP)
        {
            hero.HP = hero.MaxHP;
        }

        Console.WriteLine($"{hero.Name} used {Name}. HP: {oldHp} -> {hero.HP}");
    }

    public override string ToString()
    {
        return $"[{Rarity}] {Name} (weight: {Weight}, +{HealAmount} HP)";
    }
}
