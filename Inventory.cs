using System;
using System.Collections;
using System.Collections.Generic;

class Inventory<T> : IEnumerable<T> where T : Item
{
    private List<T> items = new List<T>();

    public double MaxWeight { get; set; }

    public Inventory(double maxWeight)
    {
        MaxWeight = maxWeight;
    }

    public double CurrentWeight
    {
        get
        {
            double sum = 0;

            for (int i = 0; i < items.Count; i++)
            {
                sum += items[i].Weight;
            }

            return sum;
        }
    }

    public void Add(T item)
    {
        if (CurrentWeight + item.Weight <= MaxWeight)
        {
            items.Add(item);
            Console.WriteLine($"{item.Name} added to inventory.");
        }
        else
        {
            Console.WriteLine("Cannot add item. Too much weight.");
        }
    }

    public void Remove(T item)
    {
        if (items.Remove(item))
        {
            Console.WriteLine($"{item.Name} removed from inventory.");
        }
        else
        {
            Console.WriteLine("Item not found.");
        }
    }

    public T? GetByName(string name)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                return items[i];
            }
        }

        return null;
    }

    public void SortByRarity()
    {
        items.Sort();
    }

    public IEnumerator<T> GetEnumerator()
    {
        return items.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}