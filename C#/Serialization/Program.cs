using System;
using System.IO;
using System.Text.Json;

class Program
{
    static void Main()
    {
        

        Product p1 = new Product(1, "Laptop", 55000);
        Product p2 = new Product(2, "Mouse", 500);
        Product p3 = new Product(3, "Keyboard", 1500);

        Product[] products = { p1, p2, p3 };


        string json = JsonSerializer.Serialize( products,new JsonSerializerOptions { WriteIndented = true }
        );

        Console.WriteLine("Serialized JSON Data:");
        Console.WriteLine(json);

    
        File.WriteAllText("products.json", json);

        Console.WriteLine("\nData saved successfully!");

        
        string data = File.ReadAllText("products.json");

        

        Product[] result =
            JsonSerializer.Deserialize<Product[]>(data);

        Console.WriteLine("\nDeserialized Product Data:");

        foreach (Product p in result)
        {
            Console.WriteLine(p);
        }
    }
}