using System;
using System.Collections.Generic;

class Program
{
    
    static void Main()    
    {
        /*try
          {
              Console.WriteLine("enter a number");
              int a=Convert.ToInt32(Console.ReadLine());

              Console.WriteLine("enter a number");
              int b=Convert.ToInt32(Console.ReadLine());

              int c=a/b;
              Console.WriteLine("result"+c);

          }
          catch(DivideByZeroException e)
          {
              Console.WriteLine("divide by zero Exception"+e.Message);
          }*/















        /*try
        {
           int [] numbers={1,2,3,4};

           Console.WriteLine(numbers[5]); 
        }
        catch(IndexOutOfRangeException e)
        {
            Console.WriteLine("indec out of raange"+e.Message);

        }*/






        try
        {
            int a=17;

            if(a<18)
            {
                throw new Exception("age is not valid");
            }
            else
            {
                Console.WriteLine("age is valid");
            }
        }
        catch(Exception e)
        {
            Console.WriteLine("given "+e.Message);
        }
    }}