class Armor : Item
{
    public int DefenseBonus { get; set; }
    public bool IsEquipped { get; set; }

    public Armor(string name, double weight, Rarity rarity, int defenseBonus)
        : base(name, weight, rarity)
    {
        DefenseBonus = defenseBonus;
        IsEquipped = false;
    }

    public override void Use(Hero hero)
    {
        hero.EquipArmor(this);
    }

    public override string ToString()
    {
        string text = "";

        if (IsEquipped)
        {
            text = ", equipped";
        }

        return $"[{Rarity}] {Name} (weight: {Weight}, defense: +{DefenseBonus}{text})";
    }
}
