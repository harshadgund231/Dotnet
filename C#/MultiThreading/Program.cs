using System;

using System.Threading;

class Program
{
   static void PrintNumbers()
    {
        for (int i=0;i<=5;i++)
        {
            Console.WriteLine($"Number {i}");
            Thread.Sleep(500);
        }
    }
    static void PrintLetter()
    {
        for (var ch='A';ch <='E';ch++)
        {
           Console.WriteLine($"Letter {ch}");
           Thread.Sleep(500); 
        }    
    }
    static void Main()
    {
      Thread t1=new Thread(PrintNumbers);
      Thread t2=new Thread(PrintLetter);

      t1.Start();

      t2.Start();
    }


   /*static void Main()
    {
        Console.WriteLine("thread");

        Thread.Sleep(200);

        Console.WriteLine("strat");

    }*/

    
    
}