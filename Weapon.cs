class Weapon : Item
{
    public int AttackBonus { get; set; }
    public bool IsEquipped { get; set; }

    public Weapon(string name, double weight, Rarity rarity, int attackBonus)
        : base(name, weight, rarity)
    {
        AttackBonus = attackBonus;
        IsEquipped = false;
    }

    public override void Use(Hero hero)
    {
        hero.EquipWeapon(this);
    }

    public override string ToString()
    {
        string text = "";

        if (IsEquipped)
        {
            text = ", equipped";
        }

        return $"[{Rarity}] {Name} (weight: {Weight}, attack: +{AttackBonus}{text})";
    }
}
