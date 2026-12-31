using System;

using multiple;

class Program
{
    static void Main()
    {
      Product[][] p=
    {
        new Product[]
        {
         new Product(101,"laptop",500),
         new Product(102,"keyboard",560),
         new Product(103,"monitor",7000)  
        },

        new Product[]
        {
         new Product(104,"mobile",50000),
         new Product(105,"car",560000),
         
        },
    }  ;

     for(int i=0;i<p.Length;i++)
        {
            for(int j=0;j<p[i].Length;j++)
            {
                 Console.WriteLine(p[i][j].id + " " +
                          p[i][j].name + " " +
                          p[i][j].salary);
            }
        }
    }
}