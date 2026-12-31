using System;

class Program
{
    static void Main()
    {
        Catelog cat=new Catelog();

        cat.AddProduct(new Product(1,"harsh",2000));
        cat.AddProduct(new Product(102,"rohit",70000));

        Console.WriteLine("First Product: " + cat[0]);

    
        cat[1] = new Product(202, "Mechanical Keyboard", 1500);

        Console.WriteLine("\nAll Products:");
        for (int i = 0; i < cat.Count; i++)
        {
            Console.WriteLine(cat[i]);
        }



    }
}