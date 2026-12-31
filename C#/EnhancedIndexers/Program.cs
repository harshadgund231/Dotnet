using System;

class Program
{
    static void Main()
    {
        Catalog cat = new Catalog();

        cat.AddProduct(new Product(1, "Harshad", 15555));
        cat.AddProduct(new Product(2, "Rohit", 15666));
        cat.AddProduct(new Product(3, "Ayush", 1588));

        Console.WriteLine(cat[0]);

    
        Console.WriteLine("Total: " + cat.Count());

       
        Product p = cat.SearchByName("Harshad");

        if (p != null)
            Console.WriteLine("Found: " + p);
        else
            Console.WriteLine("Not Found");

        
        cat.RemoveProduct(2);

        Console.WriteLine("\nAfter removing:");

        for (int i = 0; i < cat.Count(); i++)
        {
            Console.WriteLine(cat[i]);
        }
    }
}