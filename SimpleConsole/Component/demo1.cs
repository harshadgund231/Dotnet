using System;
using System.Data.Common;

namespace demo1
{
    interface Employee
    {
        public void Display();
        public void calculate();
    }

      public class Developer : Employee
    {
        public int id;
        public String name;
        public int salary;

         public Developer(int id,String name,int salary)
          {
            this.id=id;
            this.name=name;
            this.salary=salary;

        }
        public void Display()
        {
            Console.WriteLine(id);
            Console.WriteLine(name);
            Console.WriteLine(salary);
        }
        public void calculate()
        {
            double bonus=salary*0.20;
            Console.WriteLine("bonus"+bonus);
        }

    }
}