abstract class Item : IComparable<Item>
{
    public string Name { get; set; }
    public double Weight { get; set; }
    public Rarity Rarity { get; set; }

    protected Item(string name, double weight, Rarity rarity)
    {
        Name = name;
        Weight = weight;
        Rarity = rarity;
    }

    public abstract void Use(Hero hero);

    public int CompareTo(Item? other)
    {
        if (other == null)
        {
            return 1;
        }

        return Rarity.CompareTo(other.Rarity);
    }
}
