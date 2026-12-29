using System;

using Interface;

class Program
{
    static void Main()
    {
        Developer dev= new Developer(1,"harsh",20000);

        Console.WriteLine("info");
        dev.display();
        
        Console.WriteLine("bonus");
        dev.calculate();
    } 
}
