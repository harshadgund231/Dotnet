using System;
using System.Collections.Generic;
using System.Linq;

public class Catalog
{
    private List<Product> products = new List<Product>();

    // Indexer
    public Product this[int index]
    {
        get
        {
            if (index >= 0 && index < products.Count)
                return products[index];

            throw new IndexOutOfRangeException("Invalid index");
        }

        set
        {
            if (index >= 0 && index < products.Count)
                products[index] = value;
            else
                throw new IndexOutOfRangeException("Invalid index");
        }
    }

    // Add
    public void AddProduct(Product p)
    {
        products.Add(p);
    }

    // Count
    public int Count()
    {
        return products.Count;
    }

    // Search
    public Product SearchByName(string name)
    {
        return products.FirstOrDefault(p => p.name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    // Remove
    public bool RemoveProduct(int id)
    {
        Product product = products.FirstOrDefault(p => p.id == id);

        if (product != null)
        {
            products.Remove(product);
            return true;
        }

        return false;
    }
}