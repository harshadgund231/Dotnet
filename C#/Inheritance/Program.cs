
using System;
using Inheritance;

class Program
{
    static void Main()
    {
        marks m = new marks();

        m.info(101, "Harsh", 98765);

        
        m.calculate(80, 85, 90);

        Console.WriteLine("Student Information:");
        m.display();

    
        Console.WriteLine("\nStudent Marks:");
        m.show();
    }
}
